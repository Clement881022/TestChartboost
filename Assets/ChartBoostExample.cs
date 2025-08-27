using UnityEngine;
using Chartboost.Core;
using Chartboost.Core.Initialization;
using Chartboost.Mediation;
using Chartboost.Mediation.Error;
using Chartboost.Mediation.Requests;
using Chartboost.Mediation.Ad.Fullscreen;
using System.Threading.Tasks;
using System.Collections.Generic;
using Chartboost.Mediation.Initialization;

public class ChartboostExample : MonoBehaviour
{
    private const string PlacementName = "Free_Draw_1";
    private readonly HashSet<string> skippablePartnerIds = new()
    {
        "admob",
        "amazon_aps",
        "applovin",
        "bidmachine",
        "fyber",
        "hyprmx",
        "google_googlebidding",
        "inmobi",
        "ironsource",
        "vungle",
        "facebook",
        "mintegral",
        "mobilefuse",
        "pangle",
        "unity",
        "verve"
    };

    void Start()
    {
        ChartboostMediation.SetPreInitializationConfiguration(new ChartboostMediationPreInitializationConfiguration(skippablePartnerIds));
        ChartboostCore.ModuleInitializationCompleted += OnSDKInitialized;
        ChartboostCore.Initialize(new SDKConfiguration("67e4eaca48e1d5db6caf7009", null));
    }

    private async void OnSDKInitialized(ModuleInitializationResult result)
    {

        FullscreenAdLoadRequest request = new(PlacementName);
        FullscreenAdLoadResult loadResult = await ChartboostMediation.LoadFullscreenAd(request);
        if (loadResult.Error.HasValue)
        {
            Debug.LogError("廣告載入失敗: " + loadResult.Error.Value.Message);
        }
        else
        {
            Debug.Log("廣告載入成功");
            IFullscreenAd ad = loadResult.Ad;
            AdShowResult showResult = await ad.Show();
            Debug.Log("廣告顯示結果: " + showResult);
            return;
        }
    }
}
