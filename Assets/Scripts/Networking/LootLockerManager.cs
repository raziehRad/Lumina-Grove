using System;
using System.Threading.Tasks;
using UnityEngine;
using LootLocker.Requests;

public class LootLockerManager : MonoBehaviour
{
    public bool isLoggedIn;

    [SerializeField] private string leaderboardKey = "38951";

    private const string NicknameKey = "PlayerNickname";

    private void Start()
    {
        StartGuestSession();
    }

    private void StartGuestSession()
    {
        LootLockerSDKManager.StartGuestSession(response =>
        {
            if (!response.success)
            {
                Debug.LogWarning(
                    "Player authentication failed: " +
                    response.errorData.message
                );

                return;
            }

            isLoggedIn = true;

            Debug.Log("Successfully authenticated player.");

            GameEvents.RaiseShowNicknamePanel();
        });
    }

    public void SubmitScore(int _score)
    {
        if (!isLoggedIn)
            return;

        LootLockerSDKManager.SubmitScore(
            "joy3uqmr",
            _score,
            leaderboardKey,
            response =>
            {
                if (!response.success)
                {
                    Debug.LogWarning(
                        "Failed to submit score: " +
                        response.errorData.message
                    );
                }
                else
                {
                    Debug.Log(
                        "Successfully submitted score: " + _score
                    );
                }
            });
    }

    public async Task<LootLockerGetScoreListResponse> GetLeaderboard()
    {
        var tcs =
            new TaskCompletionSource<LootLockerGetScoreListResponse>();

        if (!isLoggedIn)
        {
            tcs.TrySetResult(null);
            return await tcs.Task;
        }

        LootLockerSDKManager.GetScoreList(
            leaderboardKey,
            50,
            0,
            response =>
            {
                if (!response.success)
                {
                    Debug.LogError(
                        "Failed to get leaderboard: " +
                        response.errorData.message
                    );
                }
                else
                {
                    Debug.Log("Leaderboard loaded successfully!");
                }

                tcs.TrySetResult(response);
            });

        return await tcs.Task;
    }

    public async Task<bool> HasChosenNickname()
    {
        var tcs = new TaskCompletionSource<string>();

        LootLockerSDKManager.GetPlayerName(response =>
        {
            if (!response.success)
            {
                tcs.TrySetException(
                    new InvalidOperationException(
                        "Failed to retrieve nickname."
                    )
                );

                return;
            }

            tcs.TrySetResult(response.name);
        });

        string serverNickname = await tcs.Task;

        // Use the existing LootLocker nickname.
        if (!string.IsNullOrWhiteSpace(serverNickname))
        {
            PlayerPrefs.SetString(NicknameKey, serverNickname);
            PlayerPrefs.Save();

            return true;
        }

        // Restore the locally saved nickname.
        string savedNickname =
            PlayerPrefs.GetString(NicknameKey, "");

        if (!string.IsNullOrWhiteSpace(savedNickname))
        {
            return await SetNickname(savedNickname);
        }

        // No nickname has been registered.
        return false;
    }

    public async Task<bool> SetNickname(string nickname)
    {
        var tcs = new TaskCompletionSource<bool>();

        LootLockerSDKManager.SetPlayerName(nickname, response =>
        {
            if (response.success)
            {
                PlayerPrefs.SetString(NicknameKey, nickname);
                PlayerPrefs.Save();

                Debug.Log("Nickname saved locally: " + nickname);
            }

            tcs.TrySetResult(response.success);
        });

        return await tcs.Task;
    }
}