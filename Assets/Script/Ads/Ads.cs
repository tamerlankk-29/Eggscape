using System;
using UnityEngine;
#if GMA
using GoogleMobileAds.Api;
using GoogleMobileAds.Common;
using GoogleMobileAds.Ump.Api;
#endif

// Реклама AdMob. ТОЛЬКО тестовые ID Google (ca-app-pub-3940256099942544/...): на них можно нажимать.
// Настоящие ID - только в финальный билд для магазина, и свою рекламу никогда не нажимать.
// Правила игры:
//   rewarded     - игрок САМ выбирает "+1 жизнь (реклама)"; награда только в reward-колбэке (досмотрел до конца)
//   interstitial - только между уровнями, не чаще 1 раза в 3 минуты (считаем от ЛЮБОЙ полноэкранной рекламы)
//   banner       - только в меню и на экране победы, в уровнях его нет (не закрывает джойстик и кнопки)
// GMA = плагин Google Mobile Ads установлен (ставит asmdef по версии пакета). Без плагина - заглушки, игра работает.
public static class Ads
{
    public const string BannerId = "ca-app-pub-3940256099942544/6300978111";        // Google test: banner
    public const string InterstitialId = "ca-app-pub-3940256099942544/1033173712";  // Google test: interstitial
    public const string RewardedId = "ca-app-pub-3940256099942544/5224354917";      // Google test: rewarded
    public const float InterstitialCooldown = 180f;                                  // 3 минуты

    static bool started;
    static float lastFullScreenAd = -999f;   // realtime последней полноэкранной рекламы
    static bool bannerWanted;

    public static bool Ready { get; private set; }   // MobileAds.Initialize закончился

#if GMA
    static RewardedAd rewarded;
    static InterstitialAd interstitial;
    static BannerView banner;
#endif

    // В проекте выключена перезагрузка домена: static живут между Play
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void ResetStatics()
    {
        started = false;
        Ready = false;
        lastFullScreenAd = -999f;
        bannerWanted = false;
#if GMA
        rewarded = null;
        interstitial = null;
        banner = null;
#endif
    }

    // Один раз при запуске (AdsBoot): сначала согласие (UMP), потом MobileAds.Initialize
    public static void Init()
    {
        if (started) return;
        started = true;
#if GMA
        ConsentInformation.Update(new ConsentRequestParameters(), (FormError updateError) =>
        {
            if (updateError != null)
            {
                Debug.LogWarning("Consent update failed: " + updateError.Message);
                TryStartAds();
                return;
            }
            ConsentForm.LoadAndShowConsentFormIfRequired((FormError formError) =>
            {
                if (formError != null) Debug.LogWarning("Consent form: " + formError.Message);
                TryStartAds();
            });
        });
#else
        Debug.Log("Ads: Google Mobile Ads plugin is not installed, ads are off");
#endif
    }

#if GMA
    // Рекламу запрашиваем только если UMP разрешает (EEA: игрок дал согласие; Казахстан: согласие не нужно)
    static void TryStartAds()
    {
        if (!ConsentInformation.CanRequestAds())
        {
            Debug.Log("Ads: no consent, no ads this launch");
            return;
        }
        MobileAds.Initialize((InitializationStatus status) =>
        {
            // колбэки рекламы приходят не из главного потока Unity -> всё, что трогает игру, через ExecuteInUpdate
            MobileAdsEventExecutor.ExecuteInUpdate(() =>
            {
                Ready = true;
                LoadRewarded();
                LoadInterstitial();
                if (bannerWanted) ShowBanner();
            });
        });
    }
#endif

    // ---------- Настройки -> "Privacy options" (нужна только игрокам из EEA/UK) ----------
    public static bool PrivacyOptionsRequired
    {
        get
        {
#if GMA
            return ConsentInformation.PrivacyOptionsRequirementStatus == PrivacyOptionsRequirementStatus.Required;
#else
            return false;
#endif
        }
    }

    public static void ShowPrivacyOptions()
    {
#if GMA
        ConsentForm.ShowPrivacyOptionsForm((FormError e) => { if (e != null) Debug.LogWarning(e.Message); });
#endif
    }

    // ---------- Rewarded: "+1 жизнь" ----------
    public static bool RewardReady
    {
        get
        {
#if GMA
            return rewarded != null && rewarded.CanShowAd();
#else
            return false;
#endif
        }
    }

#if GMA
    static void LoadRewarded()
    {
        RewardedAd.Load(RewardedId, new AdRequest(), (RewardedAd ad, LoadAdError error) =>
        {
            if (error != null || ad == null) { Debug.LogWarning("Rewarded not loaded: " + error); return; }
            rewarded = ad;
        });
    }
#endif

    // onReward - ТОЛЬКО когда игрок досмотрел (reward-колбэк). onClosed - всегда, когда реклама закрылась
    public static void ShowRewarded(Action onReward, Action onClosed)
    {
#if GMA
        if (!RewardReady) { onClosed?.Invoke(); return; }
        RewardedAd ad = rewarded;
        rewarded = null;                                  // одна реклама = один показ
        lastFullScreenAd = Time.realtimeSinceStartup;
        ad.OnAdFullScreenContentClosed += () => MobileAdsEventExecutor.ExecuteInUpdate(() =>
        {
            ad.Destroy();
            LoadRewarded();                               // сразу готовим следующую
            onClosed?.Invoke();
        });
        ad.OnAdFullScreenContentFailed += (AdError e) => MobileAdsEventExecutor.ExecuteInUpdate(() =>
        {
            Debug.LogWarning("Rewarded failed to show: " + e);
            ad.Destroy();
            LoadRewarded();
            onClosed?.Invoke();
        });
        ad.Show((Reward reward) => MobileAdsEventExecutor.ExecuteInUpdate(() => onReward?.Invoke()));
#else
        onClosed?.Invoke();
#endif
    }

    // ---------- Interstitial: только между уровнями ----------
#if GMA
    static void LoadInterstitial()
    {
        InterstitialAd.Load(InterstitialId, new AdRequest(), (InterstitialAd ad, LoadAdError error) =>
        {
            if (error != null || ad == null) { Debug.LogWarning("Interstitial not loaded: " + error); return; }
            interstitial = ad;
        });
    }
#endif

    // true = реклама показана, onDone вызовется после закрытия. false = рекламы нет, продолжай сам
    public static bool TryInterstitial(Action onDone)
    {
#if GMA
        bool cooledDown = Time.realtimeSinceStartup - lastFullScreenAd >= InterstitialCooldown;
        if (!cooledDown || interstitial == null || !interstitial.CanShowAd()) return false;
        InterstitialAd ad = interstitial;
        interstitial = null;
        lastFullScreenAd = Time.realtimeSinceStartup;
        ad.OnAdFullScreenContentClosed += () => MobileAdsEventExecutor.ExecuteInUpdate(() =>
        {
            ad.Destroy();
            LoadInterstitial();
            onDone?.Invoke();
        });
        ad.OnAdFullScreenContentFailed += (AdError e) => MobileAdsEventExecutor.ExecuteInUpdate(() =>
        {
            ad.Destroy();
            LoadInterstitial();
            onDone?.Invoke();
        });
        ad.Show();
        return true;
#else
        return false;
#endif
    }

    // ---------- Banner: только в меню ----------
    public static void ShowBanner()
    {
        bannerWanted = true;
#if GMA
        if (!Ready) return;                               // покажем, когда Initialize закончится
        if (banner == null)
        {
            banner = new BannerView(BannerId, AdSize.Banner, AdPosition.Top);
            banner.LoadAd(new AdRequest());
        }
        else banner.Show();
#endif
    }

    public static void HideBanner()
    {
        bannerWanted = false;
#if GMA
        if (banner != null) { banner.Destroy(); banner = null; }   // лекция: Destroy, когда начинается уровень
#endif
    }
}
