# Hybrid-Casual Puzzle Monetization: Models and Benchmarks for Android (2024–2026)

Research date: 2026-12-16. 15 tool calls. Most numbers come from vendor reports (AppMagic, Sensor Tower, TopOn, GameAnalytics, Adjust) or from secondary summaries of them (GameDev Reports, GameGrowthAdvisor). Each one is marked with its date. Data from before 2024 is labelled "OLDER".

## 1. What "hybrid-casual" means in 2024–2026 and how the ad/IAP split has shifted

### Takeaway
Hybrid-casual puzzle games have moved toward IAP. In Q2 2025, puzzle was more than 50% of top-10 hybrid-casual IAP revenue, and the leading titles (Color Block Jam, Pixel Flow!, Screwdom) earn most of their money from IAP that comes from difficulty, lives and fail offers. Ads remain the larger share of revenue in emerging markets such as Vietnam and India.

### Cited Findings
- Q1 2025: the top 10 hybrid-casual games made $87M net IAP, +67% YoY. Puzzle was 48% of that revenue and Arcade 45% (Arcade had been 77% in Q1 2023 and 52% in Q1 2024). Within puzzle, Block 71%, Screw 20%, Sort 9%. — [AppMagic, Apr 23 2025](https://appmagic.rocks/blog/hybridcasual-q1-2025)
- Q1 2025 title details: Color Block Jam (Rollic) made $25M, up from $175K in Q4 2024. Early levels have no ads, and banners and interstitials appear later. Difficulty rises from level 20–25. The first session lasts 20–30 minutes. It has limited lives and only permanent bundles in the shop. Screwdom (iKame, a Vietnamese studio) made $3.6M. iKame has released 9 screw-puzzle titles, and Screw Out made about $14M from about 20M downloads. Mob Control (Voodoo): any purchase removes interstitials and banners. — [AppMagic, Apr 2025](https://appmagic.rocks/blog/hybridcasual-q1-2025)
- Q2 2025 top 10 by revenue: Color Block Jam $42M; Screwdom $27.1M (+705% QoQ); All in Hole $22.3M; Pocket Champs $8.2M; Mob Control $6.5M; Hole People about $5M; Cube Jam 3D about $4.7M; Tower War $3.5M; Epic Plane Evolution $3.5M; Knit Out $3.4M. Puzzle was more than 50% of hybrid-casual revenue, and top-10 IAP was about 2x YoY. — [AppMagic, Aug 25 2025](https://appmagic.rocks/blog/q2hybridcasual-2025)
- Sensor Tower ad data, Jan 2025–May 2026: puzzle earns 53% of all mobile-game ad revenue. By business model, hypercasual has about 40%, casual about 40% and hybridcasual 16%. Ads make up about 55–70% of game revenue in growing markets (India, Indonesia, Brazil). IAP makes up 77–90% in mature markets (US, CA, KR, JP). Vietnam is one of the 19 markets tracked. — [Sensor Tower via GameDev Reports, 2026](https://gamedevreports.substack.com/p/sensor-tower-mobile-game-ad-monetization)
- Case studies from the same report: Pixel Flow! (launched Aug 2025) makes about $34M/month, of which IAP is about $26M and ads $7–8M. Gecko Out is 81–90% IAP. Candy Crush gets only 10–15% of its revenue from ads. Block Blast! earned $127M in ad revenue in Jan–May 2026. — [Sensor Tower via GameDev Reports, 2026](https://gamedevreports.substack.com/p/sensor-tower-mobile-game-ad-monetization)
- Rule of thumb from a mediation vendor: many casual titles land near a 50/50 ads/IAP split, and logic/puzzle games are often about 30% ads / 70% IAP. Tier-3 markets (including Vietnam) lean on ads, so tune ad load there. Tier-1 markets should push IAP. — [CAS.AI, Oct 2025, updated May 2026](https://cas.ai/blog/hybrid-monetization-in-mobile-games-a-practical-guide/)
- Conflicting claims: Gamigion describes the typical hybrid-casual IAP share as 40–50% but also says most revenue comes from ads. No dataset is cited for either. — [Gamigion](https://www.gamigion.com/?p=19347)

### Inferences
- In 2025–26 a hybrid-casual puzzle game is a simple, readable core with a long level list. Fail states come from a timer or move limit. Monetization adds limited lives, a fail/continue offer, coin packs, a pass, and ads that are delayed or removed for payers.
- A game that starts in SEA/Vietnam should expect most early revenue from ads. The IAP features should still be built from day one, because the money comes when the game scales into tier-1 markets.

### Gaps
- I found no clean, audited ad/IAP split for hybrid-casual puzzle as a whole. AppMagic reports IAP only, and Sensor Tower's ad estimates are noisier than its IAP estimates.

## 2. Ad monetization best practice and eCPM/ARPDAU benchmarks

### Takeaway
Rewarded video should be the main ad format in a hybrid puzzle game. Interstitials should start late (not level 1), appear only at natural breaks, and never be shown to payers. Rewarded eCPM in SEA is about 1/5 of the US/EU level, so a Vietnam-first launch will see low ad ARPDAU.

### Cited Findings
- When interstitials start: an ironSource test found better retention and ARPU when the first interstitial came at level 3–8 instead of level 1. For casual, midcore and hardcore genres, ironSource suggests waiting at least 2 weeks before any interstitial so payers and ad whales can be identified first. It recommends excluding payers and heavy rewarded-video watchers from interstitials. For puzzle games, it recommends placing the interstitial before the end-of-level rewarded offer ("before" flow). Use A/B tests of about 2 weeks; if D1 retention drops without a large ARPU gain, reduce frequency. — [Unity/ironSource blog, Mar 7 2021 (OLDER)](https://unity.com/blog/best-practices-for-maximizing-revenue-from-interstitial-ads-in-your-app)
- Pacing references: Facebook Instant Games suggests 60–90 seconds between interstitials for casual games — [Meta docs](https://developers.facebook.com/documentation/games/monetize/in-app-ads/interstitial-ads). Hyper-casual starting points are 3–4 interstitials and 2–3 rewarded ads per user per day, scaled up only if retention holds. Casual/hybrid games should show interstitials only at natural breaks. A change counts as good if retention drops by 1 percentage point or less while ARPDAU rises (7–14 day tests). Use banners when sessions run 5–7 minutes or longer. — [CAS.AI, 2025–26](https://cas.ai/blog/hybrid-monetization-in-mobile-games-a-practical-guide/)
- Rewarded completion rate is above 95%, and tier-1 eCPM is $15–30. This is a single vendor's claim and has not been verified. — [Adapty](https://adapty.io/blog/markdown/mobile-interstitial-ads.md)
- Rewarded eCPM for casual games on Android, H1 2025: EU+NA $8.90; HK/MO/TW $7.42; JP/KR $6.87; LATAM $2.18; SEA $1.64; South Asia/India $0.10. Overall casual Android rewarded eCPM fell from $3.60 (H1 2023) to $3.02 (H1 2025). — [TopOn H1 2025 via GameGrowthAdvisor, Mar 2026](https://gamegrowthadvisor.com/blog/2026-03-17-mobile-game-kpis-benchmarks-2026/); TopOn also reports Android rewarded eCPM -7% YoY and interstitial -11% YoY — [TopOn report PDF](https://mores.toponad.com/reports/TopOn%20Global%20Mobile%20Games%20Monetization%20Report%20_%202025%20H1.pdf)
- Appodeal, Q4 2024, Android: rewarded eCPM about $9.0 in North America and $8.2 in APAC; interstitial about $9.6 in NA; US rewarded about $30 (the platform for that figure is unclear). Appodeal's numbers differ from TopOn's by several times. — [Appodeal Q4 2024 report](https://appodeal.com/wp-content/uploads/2025/03/Quarterly_Mobile_eCPM_Report_-_Q4_2024.pdf)
- ARPDAU by model: casual ads-only $0.01–0.05; hypercasual $0.03–0.08; hybrid casual with IAP at 40–60% of revenue $0.15–0.50. — [GameGrowthAdvisor, Mar 2026](https://gamegrowthadvisor.com/blog/2026-03-17-mobile-game-kpis-benchmarks-2026/) (aggregated; the article itself rates its confidence as moderate)
- Mediation: AppLovin had 36% and AdMob 29% of mobile-game ad revenue (Jan 2025–May 2026). King earns 50.8% of its ad revenue through AdMob. — [Sensor Tower via GameDev Reports](https://gamedevreports.substack.com/p/sensor-tower-mobile-game-ad-monetization)
- Ad removal: Mob Control removes interstitials and banners after any IAP. Epic Plane Evolution raised its Remove Ads price from $2.00 to $6.99 (Apr 2025). Hole People's "No Ads", Fail offers and battle pass together make up about 30% of monthly IAP. — [AppMagic Q2 2025](https://appmagic.rocks/blog/q2hybridcasual-2025)

### Inferences
- Suggested setup for this game: rewarded ads for extra lives, coins and continues; no interstitials for roughly the first 10–20 levels or the first sessions, in line with Color Block Jam's ad-free early levels; payers excluded. Use AppLovin MAX or LevelPlay with AdMob as a bidder. Sell No-Ads at about $2.99–6.99 and test the price.
- At SEA rewarded eCPM of about $1.64, 3 rewarded views per DAU per day comes to about $0.005 ARPDAU from rewarded ads. Ads alone will not cover tier-1 user acquisition.

### Gaps
- No credible benchmark for rewarded engagement rate (% of DAU who watch) by genre. GameGrowthAdvisor also lists this as unverified.
- No Vietnam-specific eCPM. SEA-level figures are used here.

## 3. IAP best practice for puzzle

### Takeaway
In top hybrid-casual puzzle games the highest-earning IAPs are the fail/continue offer ($4.99–5.99, about 15–33% of IAP) and a cheap $1.99 coin pack, which is the most common first purchase. A pass adds about 5–8% of IAP, and tiered piggy banks and beginner bundles are standard.

### Cited Findings
- Fail offers: Color Block Jam's $4.99 fail offer brings in more than 20% of IAP and is its top purchase. It accounts for about 27% of first purchases; the $1.99 coin pack accounts for about 40%. Pixel Flow's $5.99 fail offer brings in about 33% of IAP and 34% of first purchases. Screwdom's $4.99 "keep up" offer brings in about 14.5% of IAP; its largest revenue items are the $9.99 beginner bundle and the $1.99 coin pack. Fail offers bring in more than 25% of earnings in Rollic's Gecko Out, Knit Out and Drop Away, and 19.4% in Coin Sort. — [AppMagic "Turning Failure into Revenue", Mar 2026](https://appmagic.rocks/blog/fail-offers)
- Passes: "By mid-2025 nearly all top Hybridcasual games featured a Season Pass." — [AppMagic Monetization Report 2025 via search summary](https://mobidictum.com/?p=206655). Hole People's Golden Pass (June 2025, 2 price tiers) brings in about 6–8% of monthly IAP. Knit Out's Thread Pass brings in 5–7%. — [AppMagic Q2 2025](https://appmagic.rocks/blog/q2hybridcasual-2025)
- Piggy bank: Cube Jam 3D replaced its single-price piggy bank with tiers from $1.99 to $14.99 and raised its fail discount offer from $4.99 to $5.99. — [AppMagic Q2 2025](https://appmagic.rocks/blog/q2hybridcasual-2025)
- Energy/lives: Hole People has limited lives, boosters bought only with soft currency, and a capped number of rewarded ads for a life or coins. Epic Plane Evolution uses tickets that refill every 20 minutes. Its gem packs went from $1.99 to $4.99 for 10 gems, $4.99 to $11.99 for 30, and $9.99 to $24.99 for 100 (Apr 2025). — [AppMagic Q2 2025](https://appmagic.rocks/blog/q2hybridcasual-2025)
- Royal Match: 5 lives that regenerate over time — [Wikipedia](https://www.Wikipedia.org/wiki/Royal_Match). Up to 8 lives with Royal Pass, and lives can be requested from team members — [Twinfinite guide](https://twinfinite.net/guides/how-to-get-more-lives-in-royal-match). Players report that +5 moves costs 900 coins and the next continue costs 1,900 (App Store reviews; anecdotal) — [App Store](https://apps.apple.com/us/app/royal-match/id1482155847)
- Starter-pack caution: Homescapes' €4.99 Starter Kit gives the worst coins-per-euro value in its mini-shop. — [Gamigion teardown](https://www.gamigion.com/?p=30897)

### Inferences
- Minimum IAP set for this game: 5 lives with timed regeneration (the 20–30 minute range is common but I could not source a benchmark); a continue offer after a fail (soft currency first, plus a $4.99 bundle on repeat fails); a $1.99 coin pack; a $9.99 beginner bundle; No-Ads; a tiered piggy bank; and a seasonal pass once the game has content cadence. Use regional pricing on Google Play for VN.
- Personalized offers are standard practice but I found no 2024–26 numbers for them.

### Gaps
- No sourced benchmark for life regeneration time. The "30 minutes" figure could not be confirmed.
- No hard numbers on the revenue lift from personalized offers or starter packs.

## 4. Live ops event types and rollout timing

### Takeaway
Top casual puzzle games run events in layers. Short-term events (win-streak, sprint races) create daily pressure. Mid-term events (weekly team and co-op contests) give a weekly rhythm. Long-term events (albums, passes) drive retention. Events are concentrated on weekends, when IAP spikes. Hybrid-casual hits can launch with little live ops: Color Block Jam reached #1 with "no heavy LiveOps".

### Cited Findings
- Royal Match was #1 casual game by IAP. During a 2-month album event (Culinary Collection) its layers were:
  - Short-term: Lava Quest win-streak (7 wins in a row) and sprint tournaments.
  - Mid-term: Weekly Contest, Team Battle, co-op Train Journey, Mission Pursuit.
  - Long-term: album collection and a seasonal pass.
  - Team Gift Offer appears in the last 3 days of an event. IAP spikes on weekends because of events.
  - Card packs are worth more as an album nears completion.
  - The most common player complaint is monetization driven by difficulty.
  — [Sensor Tower, 2026](https://sensortower.com/blog/what-royal-matchs-calendar-teaches-about-live-ops-in-2026)
- Genre baseline for match games: at least 2 standard tournaments, 1 sprint-goal and 1 sprint-time tournament. Sprint-time events run about 9.4 times per month per game. — [Sensor Tower, 2026](https://sensortower.com/blog/what-royal-matchs-calendar-teaches-about-live-ops-in-2026)
- Lava Quest: 7 levels in 24 hours; after a loss, a new attempt opens after 30 minutes. — [This Week in LiveOps](https://thisweekinliveops.substack.com/p/this-week-in-liveops-royal-matchs)
- Hybrid-casual events seen: Cube Jam 3D runs leaderboards, weekly quests, lucky spins, milestone events and time-limited challenges. Screwdom and All in Hole run themed events and paid passes. Color Block Jam is IAP-focused with no heavy live ops. — [AppMagic Q2 2025](https://appmagic.rocks/blog/q2hybridcasual-2025)

### Inferences
- Suggested rollout:
  - Soft launch: core game, lives and offers only.
  - Next: a daily login calendar and a win-streak event.
  - When scaling: a weekly race and a pass.
  - Later: album/collection and team features.
- Lucky spin, and any paid random reward, requires odds disclosure on Google Play (see section 5).

### Gaps
- No public data on the revenue or retention lift of each event type. The Sensor Tower article gives no dollar figures.
- No public timing benchmarks for when to launch each event after launch.

## 5. KPI benchmarks (CPI, retention, playtime, ARPDAU, conversion, LTV) and Google Play policy

### Takeaway
Median D1/D7/D30 retention across all games is about 22% / 3.4–3.9% / 0.7–0.8%, and puzzle is among the best-retaining genres. Android CPI for casual and puzzle is about $1.50–3.50 in the US versus $0.20–0.60 in SEA. Daily payer conversion is about 1%. Google Play requires odds disclosure for paid randomized items.

### Cited Findings
- Retention, all genres, GameAnalytics 2025/26:

  | Band | D1 | D7 | D30 |
  |---|---|---|---|
  | Median | ~22% | 3.4–3.9% | 0.68–0.79% |
  | Top 10% | ~40% | ~11–12% | ~4% |
  | Top 1% | 64–68% | 25%+ | 13–15% |

  — [GameGrowthAdvisor, Mar 2026](https://gamegrowthadvisor.com/blog/2026-03-17-mobile-game-kpis-benchmarks-2026/); [GameDev Reports on GA 2025](https://gamedevreports.substack.com/p/gameanalytics-mobile-gaming-benchmarks)
- Board, card and puzzle games have the highest short- and long-term retention. — [GameAnalytics 2025 via GameDev Reports](https://gamedevreports.substack.com/p/gameanalytics-mobile-gaming-benchmarks)
- Casual/puzzle on Android (paid traffic): D1 28–32%, D7 9–12%, D30 3.5–5%. — [AppsFlyer Q3 2022 data via GameGrowthAdvisor (OLDER)](https://gamegrowthadvisor.com/blog/2026-03-17-mobile-game-kpis-benchmarks-2026/)
- Adjust (2025 data): all-genre D1 is 27%. Average gaming CPI is $0.56 (+30% YoY), and CPM is $4.34. — [via GameGrowthAdvisor](https://gamegrowthadvisor.com/blog/2026-03-17-mobile-game-kpis-benchmarks-2026/)
- Playtime medians: session 3.1–3.5 minutes; 3.8–3.9 sessions per day; about 12 minutes per day. Top 1% games: about 94–99 minutes per day. — [GameAnalytics via GameGrowthAdvisor](https://gamegrowthadvisor.com/blog/2026-03-17-mobile-game-kpis-benchmarks-2026/)
- Android CPI for casual/puzzle (moderate to low confidence): US $1.50–3.50; UK/CA/AU $1.00–2.50; Western Europe $0.60–1.50; LATAM $0.15–0.60; SEA $0.20–0.60; India $0.08–0.30. Liftoff D30 ROAS for casual: 15% on Android vs 47% on iOS. Rule of thumb: CPI should be 30–70% of projected LTV. — [GameGrowthAdvisor, Mar 2026](https://gamegrowthadvisor.com/blog/2026-03-17-mobile-game-kpis-benchmarks-2026/)
- Payer conversion: daily conversion is about 1%. GameAnalytics top-15% games reach 0.8–1.2% daily. D90 ARPPU is about $7–10 (all genres). — [Playio](https://blog.playio.co/arppu-mobile-games). Fewer than 5% of users spend — [AppsFlyer 2024](https://www.appsflyer.com/resources/reports/gaming-app-marketing-2024-report/)
- Vietnam: 2025 mobile game revenue was about $825M, and only 7–10% of players spend. — [PocketGamer.biz](https://www.pocketgamer.biz/vietnams-mobile-games-market-reached-825m-in-revenue-in-2025). Vietnamese studios produced 4.9B downloads, second in the world, but only about 5.5% of those downloads came from the domestic market. — [VietnamNet](https://vietnamnet.vn/en/vietnam-s-mobile-games-rank-second-globally-in-downloads-2509430.html)
- Google Play policy: apps that sell randomized virtual items ("loot boxes") must clearly disclose the odds before purchase. This rule has been in place since May 2019. — [PocketGamer.biz 2019](https://pocketgamer.biz/news/70844/google-play-developers-must-now-disclose-loot-box-odds/); [Google Play payments policy](https://play.google.com/about/monetization-ads/payments)
- Google Play stability thresholds: crash rate 1.09% and ANR rate 0.47% of daily users. — [via GameGrowthAdvisor](https://gamegrowthadvisor.com/blog/2026-03-17-mobile-game-kpis-benchmarks-2026/)

### Inferences
- Reasonable soft-launch targets for a puzzle game aiming for the top 25%: D1 at least 35–40%, D7 at least 12%, D30 at least 4%, and playtime above 20 minutes per day. These are derived from the percentiles above, not sourced as puzzle-specific targets.
- With SEA CPI of $0.20–0.60 and ad-only ARPDAU of about $0.01–0.05, paid UA in Vietnam only pays back if retention is strong. Soft-launch in SEA/LATAM to test KPIs cheaply, then validate IAP in a tier-1 test market.

### Gaps
- No public puzzle-specific payer conversion rate or LTV benchmarks for 2024–26.
- I could not confirm the current wording of Google Play's odds-disclosure policy, or whether any ad policy has changed since 2024. Check the live Policy Center.
