using UnityEngine;
using UnityEngine.UI;
using System;
using System.Collections;
using TMPro;

namespace DailyRewardSystem
{
	public enum RewardType
	{
		Coins,
		Diamonds,
		SpinWheel,
		Gift
	}

	[Serializable]
	public struct Reward
	{
		public RewardType Type;
		public int Amount;
	}

	public class DailyRewards : MonoBehaviour
	{

		[Header("Reward UI")]
        [SerializeField] GameObject rewardsPanel;
        [SerializeField] Button claimButton;
		[SerializeField] GameObject rewardsNotification;
		public GameObject[] rewardComplete;
        public GameObject spinWheelPanel;


        [Space]
		[Header("Rewards Database")]
		[SerializeField] RewardsDatabase rewardsDB;

        [Space]
        [Header("Rewards Data")]
        [SerializeField] TMP_Text namee;
        [SerializeField] TMP_Text rewardText;
        [SerializeField] GameObject[] iconSprite;
        
		[Space]
		[Header("FX")]
		//[SerializeField] ParticleSystem fxCoins;


		[Space]
		[Header("Timing")]
		//wait 23 Hours to activate the next reward (it's better to use 23h instead of 24h)
		[SerializeField] double nextRewardDelay = 23f;
		//check if reward is available every 5 seconds
		[SerializeField] float checkForRewardDelay = 5f;

		public AdsManager adsManager;

		public int nextRewardIndex;
		private bool isRewardReady = false;

		void Start()
		{

            Initialize();

			StopAllCoroutines();
			StartCoroutine(CheckForRewards());

            foreach (var rewCom in rewardComplete)
            {
                rewCom.SetActive(false);

            }
			if(nextRewardIndex != 0)
			{
                for (int i = 0; i < nextRewardIndex; i++)
                {
                    rewardComplete[i].SetActive(true);
                }
            }
            
        }

		void Initialize()
		{
			nextRewardIndex = PlayerPrefs.GetInt("Next_Reward_Index",0);

			claimButton.onClick.RemoveAllListeners();
			claimButton.onClick.AddListener(OnClaimButtonClick);

			//Check if the game is opened for the first time then set Reward_Claim_Datetime to the current datetime
			if (string.IsNullOrEmpty(PlayerPrefs.GetString("Reward_Claim_Datetime")))
			{
                ActivateReward();

                PlayerPrefs.SetString("Reward_Claim_Datetime", DateTime.Now.ToString());
            }

        }

		IEnumerator CheckForRewards()
		{
			while (true)
			{
				if (!isRewardReady)
				{
					DateTime currentDatetime = DateTime.Now;
					DateTime rewardClaimDatetime = DateTime.Parse(PlayerPrefs.GetString("Reward_Claim_Datetime", currentDatetime.ToString()));

					//get total Hours between this 2 dates
					double elapsedHours = (currentDatetime - rewardClaimDatetime).TotalHours;

					if (elapsedHours >= nextRewardDelay)
						ActivateReward();
					else
						DesactivateReward();
				}

				yield return new WaitForSeconds(checkForRewardDelay);
			}
		}

		void ActivateReward()
		{
			isRewardReady = true;

            rewardsNotification.SetActive(true);
			rewardsPanel.SetActive(true);

            //Update Reward UI
            Reward reward = rewardsDB.GetReward(nextRewardIndex);

			//Icon
			foreach(var iconSprite in iconSprite)
			{
                iconSprite.SetActive(false);

            }
            iconSprite[nextRewardIndex].SetActive(true);
			namee.text = reward.Type.ToString();
            rewardText.text = "+" + reward.Amount.ToString();
        }

        void DesactivateReward()
		{
			isRewardReady = false;
            rewardsNotification.SetActive(false);
			rewardsPanel.SetActive(false);

        }

		void OnClaimButtonClick()
		{
			Reward reward = rewardsDB.GetReward(nextRewardIndex);

            //check reward type
            if (reward.Type == RewardType.Coins)
            {
                Debug.Log("<color=yellow>" + reward.Type.ToString() + " Claimed : </color>+" + reward.Amount);
                PlayerPrefs.SetInt("Coins", PlayerPrefs.GetInt("Coins") + reward.Amount);
                //fxCoins.Play();
		    }
			else if (reward.Type == RewardType.Diamonds)
			{
                Debug.Log("<color=blue>" + reward.Type.ToString() + " Claimed : </color>+" + reward.Amount);
                PlayerPrefs.SetInt("Diamonds", PlayerPrefs.GetInt("Diamonds") + reward.Amount);
                //fxCoins.Play();
            }
            else if (reward.Type == RewardType.SpinWheel)
            {
				spinWheelPanel.SetActive(true);
                PlayerPrefs.SetInt("Spin_AD", PlayerPrefs.GetInt("Spin_AD") + 4);
            }
            else if (reward.Type == RewardType.Gift)
            {
                Debug.Log("<color=yellow>" + reward.Type.ToString() + " Claimed : </color>+" + reward.Amount);
                PlayerPrefs.SetInt("Coins", PlayerPrefs.GetInt("Coins") + reward.Amount);
            }
            for (int i = 0; i <= nextRewardIndex; i++)
            {
                rewardComplete[i].SetActive(true);
            }


            //Save next reward index
            nextRewardIndex++;
            if (nextRewardIndex >= rewardsDB.rewardsCount)
			{
                for (int i = 0; i <= nextRewardIndex-1; i++)
                {
                    rewardComplete[i].SetActive(false);
                }
                nextRewardIndex = 0;

                
            }
                


            PlayerPrefs.SetInt("Next_Reward_Index", nextRewardIndex);

            //Save DateTime of the last Claim Click
            PlayerPrefs.SetString("Reward_Claim_Datetime", DateTime.Now.ToString());

            DesactivateReward();

           // adsManager.InterstitialADWatch();


        }
    }
}

