using System;
using System.Collections.Generic;
using Firebase;
using Firebase.Database;
using Firebase.Extensions;
using UnityEngine;

public class FirebaseManager : MonoBehaviour
{
    public static FirebaseManager Instance { get; private set; }

    private DatabaseReference databaseReference;
    private bool isInitialized = false;

    void Awake()
    {
        // Singleton pattern
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
            InitializeFirebase();
        }
        else
        {
            Destroy(gameObject);
        }
    }

    void InitializeFirebase()
    {
        FirebaseApp.CheckAndFixDependenciesAsync().ContinueWithOnMainThread(task =>
        {
            if (task.Result == DependencyStatus.Available)
            {
                // databaseReference = FirebaseDatabase.DefaultInstance.RootReference;
                databaseReference = FirebaseDatabase.GetInstance("https://asteriod-avoider-e38d6-default-rtdb.firebaseio.com/").RootReference;
                isInitialized = true;
                Debug.Log("Firebase initialized successfully");
            }
            else
            {
                Debug.LogError($"Firebase initialization failed: {task.Result}");
            }
        });
    }

    public void SaveScore(string playerName, int score, Action<bool> onComplete = null)
    {
        if (!isInitialized)
        {
            Debug.LogError("Firebase not initialized yet!");
            onComplete?.Invoke(false);
            return;
        }

        if (string.IsNullOrEmpty(playerName))
        {
            playerName = "Anonymous";
        }

        ScoreEntry entry = new ScoreEntry(playerName, score);
        string json = JsonUtility.ToJson(entry);
        string key = databaseReference.Child("scores").Push().Key;

        databaseReference.Child("scores").Child(key).SetRawJsonValueAsync(json)
            .ContinueWithOnMainThread(task =>
            {
                if (task.IsCompleted)
                {
                    Debug.Log($"Score saved: {playerName} - {score}");
                    onComplete?.Invoke(true);
                }
                else if (task.IsFaulted)
                {
                    Debug.LogError($"Failed to save score: {task.Exception}");
                    onComplete?.Invoke(false);
                }
            });
    }

    public void LoadLeaderboard(int limit, Action<List<ScoreEntry>> onComplete)
    {
        if (!isInitialized)
        {
            Debug.LogError("Firebase not initialized yet!");
            onComplete?.Invoke(new List<ScoreEntry>());
            return;
        }

        // Get all scores first, then sort and limit client-side for proper ordering
        databaseReference.Child("scores")
            .OrderByChild("score")
            .GetValueAsync()
            .ContinueWithOnMainThread(task =>
            {
                if (task.IsCompleted)
                {
                    List<ScoreEntry> scores = new List<ScoreEntry>();
                    DataSnapshot snapshot = task.Result;

                    if (snapshot.Exists)
                    {
                        foreach (DataSnapshot child in snapshot.Children)
                        {
                            try
                            {
                                ScoreEntry entry = JsonUtility.FromJson<ScoreEntry>(child.GetRawJsonValue());
                                scores.Add(entry);
                            }
                            catch (Exception e)
                            {
                                Debug.LogError($"Error parsing score entry: {e.Message}");
                            }
                        }

                        // Sort descending (highest score first) and limit
                        scores.Sort((a, b) => b.score.CompareTo(a.score));
                        if (scores.Count > limit)
                        {
                            scores = scores.GetRange(0, limit);
                        }
                    }

                    onComplete?.Invoke(scores);
                }
                else if (task.IsFaulted)
                {
                    Debug.LogError($"Failed to load leaderboard: {task.Exception}");
                    onComplete?.Invoke(new List<ScoreEntry>());
                }
            });
    }

    public bool IsInitialized()
    {
        return isInitialized;
    }
}

