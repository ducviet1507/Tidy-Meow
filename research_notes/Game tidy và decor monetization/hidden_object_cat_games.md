# Hidden-Object / "Find It" Games & Cat-Themed Casual Games — references for "Kitten Hide & Seek"

Research date: 2026-12-16. Scope 2024–2026; older data marked. Most numbers are third-party tracker estimates (AppGoblin, Sensor Tower free blog snapshots, Adapty). They are not company disclosures, and different trackers do not agree with each other.

## 1. Hidden-object / find games: gameplay, structure, hints, monetization, performance

### Takeaway
The genre is split. **Story-driven, IAP-heavy hidden-object games** (June's Journey, Seekers Notes, Manor Matters) make the most money, earning weekly revenue in the hundreds of thousands to millions of US$ in the US. **Single-image "find the cat / find X" apps** (Find Out, Find Hidden Cats) mostly earn from ads, get very large install counts and earn little per user. A plain-image cat-finder can reach millions of installs quickly, but its monthly revenue estimates are only in the tens of thousands of US$.

### Cited Findings
- Top-5 US hidden-object games by revenue in Q4 2025 (Sensor Tower): June's Journey (Wooga) peaked at ~$1.3M/week in late Oct; Seekers Notes (Mytona) ~$434K/week; Manor Matters (Playrix) ~$216K/week; Unsolved (Artifex Mundi) ~$155K/week; Sherlock (G5) $99K/week. The figures mix peak and end-of-quarter weeks. — [Sensor Tower Q4 2025 US](https://sensortower.com/blog/2025-q4-unified-top-5-hidden-objects-games-revenue-us-6017d22b241bc16eb8f7b5dc)
- June's Journey, US Q2 2025: revenue peaked at ~$1.97M in late May. Weekly downloads fell from ~31.2K to ~24.1K. — [Sensor Tower Q2 2025 US](https://sensortower.com/blog/2025-q2-unified-top-5-hidden%20objects%20games-revenue-us-6017d22b241bc16eb8f7b5dc)
- **Find Out – Hidden Objects** (Focus apps, HK; released 23 Dec 2019, older title still live): 73.3M installs, 662K ratings at 4.63★, monetization estimated at **72% ads / 28% IAP**, est. **$200K+/month**. Uses theme packs (Animal, Ocean, Travel…). The Play listing shows 50M+, "Contains ads" and IAP. The game bundles modes (spot-the-difference, find objects, mystery). — [AppGoblin](https://appgoblin.info/apps/com.find.out.hidden.objects); [Google Play event page](https://play.google.com/store/apps/eventdetails/4828138234867667836); [BlueStacks](https://www.bluestacks.com/campaign/com.find.out.hidden.objects/en)
- **Find Hidden Cats – Spot it!** (Playful Bytes, HK; released 5 Sep 2025): AppGoblin shows **2.6M installs**, 4.77★ from 12K ratings, **100% ads / 0% IAP**, 18 ad networks (AdMob, AppLovin, Unity mediation), est. **$10K+/month**. Gameplay: hand-drawn scenes with 1,000+ illustrations, chapters (Vintage Diner, Starry Library, Secret Garden), swipe/pinch to explore, tapping a cat makes it meow, a "Friendly Prop" gives hints, **no timers**. Note: an earlier search snippet from the same site showed ~455.7K installs / 44K MAU. Either the figure grew or the snapshot was stale, so treat it with caution. — [AppGoblin](https://appgoblin.info/apps/spot.hidden.cat.find.hidden.objects)
- **Find The Cat – Hidden Objects** (Agave Games), US iOS Q1 2025: weekly downloads went from ~56K down to ~43.5K, and weekly revenue peaked at only ~$1.3K. This shows downloads are high but IAP is tiny. — [Sensor Tower Q1 2025 iOS units US](https://sensortower.com/blog/2025-q1-ios-top-5-hidden%20objects%20games-units-us-6017d22b241bc16eb8f7b5dc)
- Another "Find It Out" clone (Ropstam) sells Remove Ads at $4.99, Unlock Complete Game at $5.99, and small hint/time bundles. Aggregated reviews of "Find It Out"-type apps complain about ads interrupting play **every 30–90 s**. — [App Store](https://apps.apple.com/app/id6475804440); [GameBrain](https://gamebrain.co/game/find-it-out-hidden-object)
- **Find Cat: Hidden Triple Object** (SnapJoy, first version Oct 2025) is a hybrid. Players find cats in black-and-white scenes and match-3 objects to clear them, and the scene regains color. It has no timers, a coloring mini-game, and racing/rank events. IAP: coin packs $1.99/$8.99, Piggy Bank $3.99, bundles $6.99/$9.99, **Master Pass $4.99**, Remove Ads $4.99, special offers $0.99–$29.99. It also contains ads. — [App Store](https://apps.apple.com/us/app/-/id6752763594)
- Premium indie references: Hidden Through Time 2: Myths & Magic (Rogueside) launched Oct 2023 on Steam at $12.99. A follow-up, *Discovery*, was announced in Apr 2024 for PC, consoles, iOS and Android. — [SteamDB](https://steamdb.info/app/2304640); [GodisaGeek](https://godisageek.com/2024/04/hidden-through-time-2-discovery-announced-coming-to-pc-consoles-and-mobile/). Hidden Folks 2 is listed for PC only and its release date is unannounced. — [GG.deals](https://gg.deals/game/hidden-folks-2/)
- Market context: casual-game IAP revenue in H1 2025 was ~$12B (+0.8% YoY, AppMagic, net IAP only). — [GameDevReports/AppMagic](https://gamedevreports.substack.com/p/appmagic-mobile-casual-games-in-h125?open=false)
- Only ~2,500 of ~190,000 mobile games released in 2025 passed 500K downloads. — [PocketGamer.biz](https://www.pocketgamer.biz/report-only-2500-of-190000-mobile-games-released-in-2025-surpassed-500000-downloads/)

### Inferences
- There are two viable models. (a) **Ad-first, light**: rewarded hints, interstitials and Remove Ads at ~$4.99, like Find Out and Find Hidden Cats. (b) **Hybrid**: coins, a pass, a piggy bank and bundles, as in the SnapJoy hybrid. The ad-first apps do best when the content is huge (1,000+ scenes) and installs are very large.
- Players clearly value "no timer, relaxing" positioning. A Paw-based fail state works against that, so it should be generous or soft (for example, out of Paws → watch an ad for +Paws, or retry for free).
- Very frequent interstitials (30–90 s) are the main source of player complaints. Show interstitials only between levels.

### Gaps
- No public revenue split for June's Journey or Seekers Notes by ads vs IAP (both are understood to be IAP-driven, but I found no figures).
- No official sales figures for Hidden Folks or Hidden Through Time on mobile.
- I found no public data on what share of revenue comes from rewarded hints in find-it apps.

## 2. Cat-themed casual hits: what makes cats perform

### Takeaway
Cats are a strong theme for downloads, but in public data the money mostly goes to a few established brands (Outfit7's Talking Tom/Angela, Battle Cats, Cats & Soup). Idle and collection games (Cats & Soup, Neko Atsume) succeed by letting players collect cats in a cozy ASMR setting with events and gacha-like collection. I found no public data on audience gender or on how cat ad creatives perform.

### Cited Findings
- **Cats & Soup** (HIDEA / NEOWIZ): **40M cumulative downloads** by Apr 2023 (older). It is an idle game with ASMR, hand-drawn pastel art, new cat breeds added at milestones, login bonuses, dice-based seasonal events and a time-capsule shop that sells past items again. — [Pocket Gamer, 18 Apr 2023](https://www.pocketgamer.com/cats-soup/40m-downloads)
- Cats & Soup in Sensor Tower's Q2 2025 top-5 cat games (Android Italy): downloads spiked to 3.5K/week and revenue peaked at $638/week. The other titles were Battle Cats, My Talking Angela 2, Office Cat: Idle Tycoon (TREEPLLA) and Simon's Cat Match! (Tactile). — [Sensor Tower](https://sensortower.com/blog/2025-q2-android-top-5-cat%20games-revenue-it-608810b928293296047965a0)
- Adapty estimates Cats & Soup at ~$100K revenue/month (Oct 2026 snapshot). An undated older entry showed ~$300K/month. — [Adapty paywall library](https://adapty.io/paywall-library/cats-soup/)
- Top US cat games by downloads, Q2 2025: **I Am Cat (Estoty)** at ~366K/week at the start of the quarter, settling around ~166K/week. It was followed by My Talking Tom 2, My Talking Angela 2, My Talking Tom Friends and My Talking Tom (Outfit7). — [Sensor Tower](https://sensortower.com/blog/2025-q2-unified-top-5-cat%20games-units-us-608810b928293296047965a0)
- **Neko Atsume 2** (Hit-Point, released Oct 2024 per Wikipedia): the App Store listing claims 33M+ downloads, but it is unclear whether that counts the whole series. AppGoblin estimates are under $10K/month per store, with the Android split at ~61% IAP / 39% ads. — [AppGoblin](https://appgoblin.info/apps/jp.co.hit_point.nekoatsume2); [Wikipedia](https://en.wikipedia.org/wiki/Neko_Atsume)
- InMobi argues that cat apps appeal across age groups and are an efficient way to reach audiences (an opinion piece with no numbers). — [InMobi blog](https://advertising.inmobi.com/blog/nine-lives-and-counting-a-short-history-of-cat-themed-apps)

### Inferences
- Collecting cats (breeds, rarity, outfits) and a cozy home or café space is the proven way to keep players coming back. Neko Atsume and Cats & Soup both have no hard fail state. A cat café meta fits this pattern well.
- Outfit7 and Estoty dominate cat downloads through character simulation, not puzzles. The "cat + puzzle" niche is held by smaller apps (Find Hidden Cats, Simon's Cat Match, SnapJoy).

### Gaps
- I found no "Cat Snack Bar" or "Purrfect Tale" performance data in the searches made.
- I found no public data on gender or age for cat-game players, or on CTR/IPM for cat ad creatives (this needs paid Sensor Tower / AppMagic ad intelligence).

## 3. Existing "remove clutter to reveal hidden animals" / pet-rescue puzzles: overlaps and differentiators

### Takeaway
The closest overlap is **Hidden Cats: Detective Agency**, which already lets players move items to look for cats behind them. Its reviews say it is hard to tell which items can be moved. "Draw to save the pet" games (Save the Doge and its clones) share the rescue theme but use a different mechanic. I found no clear 2024–2026 hit that combines **isometric cluttered rooms, an action budget, and a rescue-café meta**.

### Cited Findings
- **Hidden Cats: Detective Agency**: its App Store listing describes moving items to look for cats behind them. A reviewer said it is "difficult to figure out which items in the levels are things you can move". The US store page returned 404 when fetched on 2026-12-16, so it may be delisted. — [App Store (search result)](https://apps.apple.com/us/app/id1534308307?l=en-us)
- Draw-line pet-rescue clones (Save The Doge, Draw To Save My Doge, Rescue The Pet, Dog Draw 2025): the player draws one line to shield a pet from bees for ~10 s. A cat version, **Oh No Cat: Drawing Puzzle**, has IAP and a timer. I found no download data. — [Save the Doge](https://apps.apple.com/app/id6468571577); [Oh No Cat](https://apps.apple.com/us/app/-/id6448965883); [Save The Dog Rescue Draw](https://apps.apple.com/us/app/id6501977129)
- SnapJoy's Find Cat: Hidden Triple Object already mixes cat-finding with clearing objects (match-3) and restoring the scene. — [App Store](https://apps.apple.com/us/app/-/id6752763594)
- Catch a Cat (older, 2018) has 5 hidden kittens per scene and no moving. — [App Store](https://apps.apple.com/us/app/catch-a-cat/id1415521575)

### Inferences
- **Whitespace:** isometric rooms with physical layers (tap small items, drag big furniture) plus a move budget plus a café built from rescued kittens. This turns passive scanning into a deduction puzzle ("which item is the kitten most likely under?"). Clues such as a twitching tail, a meow or a small bump in a blanket can make the deduction fair.
- **Risk 1 (readability):** Detective Agency's main complaint is that players cannot tell what is movable. Kitten Hide & Seek needs clear signals: an outline or wobble on interactable items, and tap vs drag shown by item size.
- **Risk 2 (fail-state friction):** competitors push "no timers, relaxing". A Paw budget that ends levels can feel punishing. The safer default is generous Paws, where only a perfect run earns 3 stars, with rewarded ads for +Paws.
- **Risk 3 (low revenue per user):** pure ad-based cat finders earn about $10K–$200K/month even with millions of installs. Combining Remove Ads, a pass, piggy bank, café cosmetics and limited-edition cats (the SnapJoy and Cats & Soup pattern) raises revenue per user.
- **Risk 4 (clone saturation):** the store has dozens of "Find the Cat" apps from 2025 alone. The isometric tidy-room mechanic and the café meta need to show up in the first 3 seconds of ad creatives to stand out.

### Gaps
- I could not verify Hidden Cats: Detective Agency's developer, installs or monetization because its page returned 404.
- I found no download or revenue data for the draw-to-save-pet clones.
- I found no data on games that use "hide and seek with a limited number of moves" with animals.

## 4. Monetization patterns typical for this space

### Takeaway
The standard stack is: **rewarded ads for hints or extra moves, interstitials between levels, and Remove Ads at ~$4.99**. Hybrid games add **coin packs, a pass (~$4.99), a piggy bank, bundles and limited-time offers**. Cat-collection games add **event and gacha cats and reselling past items**.

### Cited Findings
- Find Out: 72% ads / 28% IAP, $200K+/month estimated. — [AppGoblin](https://appgoblin.info/apps/com.find.out.hidden.objects)
- Find Hidden Cats: 100% ads, AdMob/AppLovin/Unity mediation, Friendly Prop hint. — [AppGoblin](https://appgoblin.info/apps/spot.hidden.cat.find.hidden.objects)
- Remove Ads $4.99, Unlock Complete Game $5.99, hint/time bundles (Ropstam's Find it Out). — [App Store](https://apps.apple.com/app/id6475804440)
- Coin packs, Piggy Bank $3.99, Master Pass $4.99, Remove Ads $4.99, offers up to $29.99, and racing/rank events (SnapJoy). — [App Store](https://apps.apple.com/us/app/-/id6752763594)
- Login bonuses, dice-based event tokens, a time-capsule shop reselling past items, and new cat breeds at milestones (Cats & Soup, 2023). — [Pocket Gamer](https://www.pocketgamer.com/cats-soup/40m-downloads)
- Ad interruptions every 30–90 s draw negative reviews. — [GameBrain](https://gamebrain.co/game/find-it-out-hidden-object)

### Inferences
- A good fit for Kitten Hide & Seek: rewarded ads for **+Paws / "Kitten Sniff" hint / revive**; interstitials only after level 5+ and only between levels; Remove Ads at $4.99; a **Cat Café Pass** with seasonal kittens and café decor; a piggy bank; limited-time event kittens with collection completion sets.

### Gaps
- I found no public benchmarks for interstitial frequency, rewarded views per DAU or eCPM specific to hidden-object or cat games.
