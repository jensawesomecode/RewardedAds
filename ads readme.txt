ads readme

1. Install the following Unity packages via the package manager: Ads Mediation from Unity Registry (ezpz) and External Dependency Manager for Unity (EDM4U) by google (hard, see below)

EDM4U Install via Package Manager
Please follow the instrustions:

open Edit/Project Settings/Package Manager
add a new Scoped Registry (or edit the existing OpenUPM entry)
Namepackage.openupm.com
URLhttps://package.openupm.com
Scope(s)com.google.external-dependency-manager
click Save or Apply
open Window/Package Manager
click +
select Add package by name...
paste com.google.external-dependency-manager into name
paste 1.2.186 into version
click Add

Please note that the above instructions may not be exact. 

2. Download the 2 ads scripts from this repo. They are designed to work with DataPersister.cs and GameData.cs. Copy them into your assets folder.

3. In unity, in your first scene that loads after DataPersister has initialized, make an empty game object that says AdLoader and drag the AdLoader script onto it. 

4. Wherever you want your rewarded ad, make a button and drag your RewardedAdPlayer script onto it. In the inspector where you assign OnClick, drag the button from the hierarchy into the object field. In the drop down menu on the left of the OnClick area in the inspector, select RewardedAdPlayer.OnShowAdButtonPressed

4a. In Unity, go to assets, external dependency manager, android resolver, resolve. You need to do this any time you change anything that touches the ads scripts or is adjacent, so your UI rewarded ad button, the first scene that holds the AdLoader, DataPersister, and GameData, as well as whatever script holds your reward mechanism, and the GDPR consent discussed next. 

5. There is legislation in Europe (GDPR) that makes it illegal to show personalized ads without consent. There is a function in the AdLoader that checks for this consent using your save and load system, and if it doesn't find it, it presumes no consent. If you want to make a pop up toast at the beginnning of your game asking for consent to show personalized ads, go for it. Otherwise, don't worry about it. 

6. We need to add your device as a test device to the ironsource dashboard for each game you're putting ads in. This dashboard is broken most of the time and requires persistence to access and find. Jen volunteers for this job.

7. In the ironsource dashboard (or sometimes the Unity ads monetization dashboard, it's not consistent) you can add your Unity project using the Unity project ID, and then set your device as a test device, and set up a test ad unit. This comes with a test ad unit ID. When you add your Unity Project, it should generate an App Key, which is different than the Unity Project ID. This function is also almost always broken and a gigantic pain in the ass, never done the same way twice. Jen volunteers for this as well. 

8. Click on your Ad Loader game object in the Inspector. There are fields for your App Key number and your Rewarded Ad Unit ID. If you're testing, do not use the production ad ID. Jen will handle this. The location of these numbers on the ironsource/unity dashboards varies and is inconsistently broken. All you need to do to go from testing to production is swap out these two numbers. 

9. The two scripts have a bazillion debug statements that can be searched for using "ads debug" in Android Logcat. 

10. If the Ad Loader somehow fails to load an ad, the RewardedAdPlayer will pop up a message to the user that says "Ad not available." If that happens, the RewardedAdPlayer sends an event to the AdLoader to load the ad immediately and it will be ready very quickly, in a few seconds. 

11. The RewardedAdPlayer persists if the user switches apps, quits the game, relaunches the game. The ad will continue to play until the user clicks to close the ad. 