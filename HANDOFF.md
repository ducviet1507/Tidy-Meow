# HANDOFF — Tidy Meow

Ghi chú để tiếp tục làm việc trên máy khác. **Cập nhật file này mỗi khi kết thúc phiên làm việc / trước khi push.**

_Cập nhật lần cuối: 2026-12-16_

## Repo & môi trường
- Remote: https://github.com/ducviet1507/Tidy-Meow (branch `main`)
- Unity: **6000.4.0f1** (URP 17.4.0) — xem `ProjectSettings/ProjectVersion.txt`
- Target: **Android trước**
- Không dùng Git LFS (chưa có file > 50MB). Nếu thêm file > 100MB thì phải bật LFS.

## MCP for Unity (Claude ↔ Unity Editor)
- Package: `com.coplaydev.unity-mcp` #v10.3.0 trong `Packages/manifest.json`.
- Server Claude (scope local, mỗi máy phải add lại): `claude mcp add UnityMCP --scope local -- uvx --from mcpforunityserver==10.3.0 mcp-for-unity` (cần `uv`). Version server phải khớp package.
- Đã chuyển `Assets/Plugins/Newtonsoft.Json.dll` (bản rip bị strip, 316KB, thiếu API → lỗi CS1501 trong unity-mcp) ra `AssetRipper/RemovedPlugins/`. Dùng package chính thức `com.unity.nuget.newtonsoft-json` (dependency của unity-mcp).
- **Package/plugin đã cài (2026-12-16):**
  - **DOTween v1.3.045** chính chủ (zip từ dotween.demigiant.com) tại `Assets/Plugins/Demigiant/DOTween`. Bản rip `Assets/Plugins/DOTween.dll` là DLL stub (thân hàm rỗng → không tween nào chạy) cùng các module `Plugins/Assembly-CSharp-firstpass/DG/` đã chuyển ra `AssetRipper/RemovedPlugins/`. Chưa chạy "Setup DOTween..." (Tools → Demigiant), vì code hiện chỉ dùng API core.
  - **TextMeshPro**: `com.unity.ugui` 2.0.0 (trên Unity 6, TMP nằm trong package này) đã thêm vào manifest; đã import TMP Essential Resources vào `Assets/TextMesh Pro/`. Bản rip `Resources/TMP Settings.asset` bị hỏng script ref → đã chuyển ra `AssetRipper/RemovedPlugins/Resources/`.
  - **2D Sprite** (`com.unity.2d.sprite`) đã có sẵn trong manifest.
- Trong Unity: Window → MCP for Unity → kiểm tra bridge đang chạy. Sau đó restart Claude Code (hoặc `/mcp` reconnect).

## Setup trên máy mới
1. `git clone https://github.com/ducviet1507/Tidy-Meow.git`
2. Mở bằng Unity Hub với đúng version 6000.4.0f1. Lần đầu mở sẽ re-import ~21k file trong `Assets/` (lâu, `Library/` không được commit).
3. Switch platform sang Android nếu cần build.

## Cấu trúc project
- Đây là project Unity **rip từ game Tidy Room** (AssetRipper), dùng làm **kho asset** cho một game puzzle MỚI — không phải clone.
- `Assets/Resources/roomitems` — ~3.9k sprite đồ vật, ~400 bộ theo theme.
- `Assets/Resources/roombackgrounds` — ~200 background phòng isometric trống.
- `Assets/Scripts/Assembly-CSharp/TidyRoom/...` — code decompile của game gốc (chỉ tham khảo).
- `Assets/Scenes/StartScene.unity` — scene gốc.
- `AuxiliaryFiles/`, `AssetRipper/` — output phụ của AssetRipper (DLL gốc, path map).
- `.gitignore` chuẩn Unity: bỏ `Library/ Temp/ Logs/ UserSettings/ Build/`, file IDE, `.apk/.aab`.

## Định hướng game (đã chốt)
- Game puzzle mới dùng asset Tidy Room.
- Gameplay **đơn giản, ít phải suy nghĩ** (hybrid-casual), thao tác drag/tap, đọc hiểu ngay.
- **KHÔNG** copy core loop gốc: tap đồ vào khay match-3, timer, thua khi đầy khay.
- Tránh puzzle logic/manh mối nặng não.

## Design MỚI (2026-12-16, đang đề xuất — thay hướng Unbox & Place bên dưới)
- User feedback: Unbox & Place chưa ổn (level cao nhiều đồ → bóng lẫn lộn). Yêu cầu: chỉ **move & tap**, có **cốt truyện về mèo**, giữ tinh thần puzzle "tìm & chọn" của game gốc nhưng không giống.
- Đề xuất chính: **"Kitten Hide & Seek"** — mèo con trốn trong phòng bừa bộn; tap đồ nhỏ để dọn, kéo đồ to sang bên để lộ chỗ trốn, tap mèo con khi thấy. Mỗi thao tác tốn 1 **Paw**; hết Paw = thua. Manh mối: đuôi thò ra, đồ rung, "zzz", dấu chân. Đồ chồng lớp: chỉ dọn được đồ trên cùng.
- Phương án phụ: "Cat Nap Path" (dọn đường cho mèo về ổ), "Cat Wishes" (mèo đòi đồ, tìm & kéo tới — gần game gốc hơn).
- Cốt truyện: trạm cứu hộ mèo / cat café; mèo con đi lạc vào 200 ngôi nhà; mèo cứu được về café (meta sưu tập mèo).
- Cần art mới: sprite mèo con nhiều tư thế (asset gốc không có sẵn).

- Phương án mới đang đề xuất (2026-12-16): **"Yarn Rescue"** — mèo con bị quấn len khắp phòng (len vắt qua đồ vật như cọc). Tap sợi len nằm trên cùng để cuộn về; kéo đồ vật làm cọc ra để nới len; mèo hết len = được cứu. Tap sợi bị đè = mèo kêu, mất 1 tim; hết tim = thua. Len cuộn được → đan đồ decor cho café (meta).
- Đánh giá asset: Hide & Seek tận dụng asset tốt nhất (`Resources/RoomItemShapes.json` = shape/touch polygon từng item, `RoomItemHint*.mat` glow). Không có level layout gốc trong rip → cần tool generate level.
- Phương án HYBRID đang đề xuất (user yêu cầu): **Hide & Seek + hộp/khay + băng chuyền** — tap đồ trong phòng → vào hộp trên băng chuyền nếu hộp đó đang đòi món/nhóm đó; không hộp nào nhận → lên kệ chờ (5 ô); kệ đầy = thua. Mục tiêu = cứu hết mèo (không phải dọn hết đồ). Cơ chế cùng họ Bus Jam / Match Factory.
- User feedback hybrid: win condition không cố định (tìm mèo HOẶC dọn hết) → khó thiết kế/đo; dọn hết đồ lại giống game gốc. Yêu cầu: mèo chỉ là cốt truyện, gameplay clean, mới, cozy, đủ sâu cho hardcore.
- Phương án đang đề xuất: **"Meow Movers" — Pack to Fit**: hộp trên băng chuyền có N ô; tap đồ trên cùng → vào hộp nếu còn đủ chỗ (đồ chiếm 1–4 ô theo kích thước), không vừa → kệ chờ (3–4 ô); hộp đầy khít → đóng & chạy đi. Thắng = gửi đủ X hộp (cố định); phòng có đồ thừa. Thua = kệ đầy. Level xác định được → solver đo độ khó.
- User: KHÔNG dùng số/tính toán (bỏ Pack to Fit). Chấp nhận core gần game gốc (find & tap) nhưng nâng cấp UX + gameplay.
- Phương án đang đề xuất: **"Find & Pack"** — thùng trên băng chuyền hiện 3 icon đồ cần tìm; tap đúng món trong phòng → bay vào thùng; tap món chưa cần → kệ chờ (5 ô), thùng khớp tới thì tự bay vào; kệ đầy = thua; thắng = gửi đủ X thùng (phòng có đồ thừa). Không timer. Kèm danh sách nâng cấp UX (tách pan/tap, kính lúp chọn đồ chồng, đồ bị đè rung + chỉ món đè, không phạt...).
- User đề xuất bổ sung: băng chuyền tự tiến 1 bậc sau mỗi n giây; thùng đầy cũng tiến và reset bộ đếm về n; không có timer cả level. Đề xuất của Claude: thùng chưa đầy bị đẩy đi thì quay về cuối hàng (giữ đồ đã có) — fail duy nhất vẫn là kệ đầy; L1–10 tắt tự chạy; n là núm chỉnh độ khó chính; cần bot mô phỏng thời gian tìm để cân level.
- User đề xuất phương án D: hết n giây chưa xong → đồ trong thùng bay về vị trí cũ trong phòng (thùng về cuối hàng, rỗng). Đánh giá: cozy, dễ phân tích (mỗi lượt thùng độc lập), nhưng timeout không còn gây thua → áp lực chỉ đến từ kệ (do tap trước đồ của thùng sau). Núm khó cho hardcore: đồ bay về chỗ cũ (dễ) vs rơi sang chỗ ngẫu nhiên (khó). Cần xử lý: chỗ cũ không còn món đỡ bên dưới.
- Nghiên cứu thị trường (2026-12-16): `reports/Game tidy và decor monetization.md` (ghi chú gốc trong `research_notes/`). Kết luận chính: tiền nằm ở điểm thất bại (fail offer/continue), Paw phải rộng rãi, meta café nhẹ kiểu area-with-tasks, rewarded ads là chính cho Android/SEA, interstitial chỉ sau L10–20.

## Design cũ: Unbox & Place (bị user chê, giữ để tham khảo)
- **Core: "Unbox & Place"** — phòng gần trống có **bóng xám** của đồ vật; tap mở thùng carton → đồ rơi ra → **kéo đồ vào đúng bóng** → snap, lên màu. Lấp hết bóng = thắng. Level 30–90s.
- Độ khó tăng nhẹ: đồ na ná (decoy), thứ tự nhẹ (kệ trước, sách sau), đồ bày lộn xộn, đồ rác phải kéo vào **thùng rác**.
- **Thua (không phải do timer): "Client Patience"** — 3 tim; kéo sai = -1 tim; hết tim = thua. Continue +2 tim (ad/coin).
- Modifier cho level khó (mỗi 3–4 level): đồ dễ vỡ → mèo phá → thảm chờ giới hạn ô (chỉ thỉnh thoảng, vì gần giống "đầy khay" của game gốc) → giới hạn lượt kéo.
- Timer chỉ dùng cho level bonus/event.
- Booster: Magnet (tự đặt 3 đồ), Flashlight (chỉ chỗ đặt), Freeze (chỉ level có timer).
- Bonus mỗi 5 level: **"Put It Back"** — nhìn phòng 3s, chó chạy qua làm loạn, kéo đồ về chỗ cũ.
- Meta: mỗi phòng = nhà một khách hàng (200 phòng); **album bộ sưu tập** ~400 bộ đồ; (phase 2) trang trí nhà riêng.
- Pacing: L1–10 không thua; từ L11 có tim; level khó fail ~25–35%, thường <10%.
- Đề xuất mặc định cho câu hỏi còn mở: ads-first (rewarded + interstitial từ L8), thua retry miễn phí (chưa có global lives), engine Unity.
- Đã loại: puzzle logic theo luật/manh mối ("House Rules") vì nặng não; "Pack It" (xếp đồ vào thùng) để dự phòng.

## Gameplay ĐÃ CHỐT: "Find & Pack" (2026-12-16)
- Thùng trên băng chuyền in hình 3 món cần tìm; chỉ thùng ở bến nhận đồ. Tap món không bị đè trong phòng → vào thùng nếu cần, không thì lên kệ chờ (5 ô). **Kệ đầy = thua.**
- Thùng đầy → gửi đi, băng chuyền tiến 1 bậc, reset bộ đếm n giây. **Hết n giây → đồ trong thùng bay về chỗ cũ trong phòng, thùng (rỗng) về cuối hàng.** Thùng mới vào bến tự hút đồ khớp từ kệ.
- **Thắng = gửi đủ X thùng** (phòng có đồ thừa). Không có timer cả level. Mèo chỉ là cốt truyện. Booster để sau.

## Prototype code (`Assets/_Game`)
- Scene: `Assets/_Game/Scenes/Loading.unity` (build index 0) → `Gameplay.unity` (index 1). Dựng bằng menu **Tidy Meow → Build All Scenes** (tự chạy 1 lần sau compile nếu scene chưa có). Tạo kèm `Data/GameTheme.asset`, `Data/Level_CatCafe.asset`. Game view dọc 1080x1920, Play từ Loading.
- Màn loading clone bố cục Duet Cats (`Resources/Prefabs/Loading Screen.prefab` bên duet-cats): art copy vào `Assets/_Game/Art/Loading/` (LoadingBarBg = Arts/UI/Loading/LoadingBar.png, LoadingBarFill = Settings/Sprites/Bar2_On.png, LoadingCat = Arts/UI/Loading/Art.png, Paw = Arts/UI/Shop/cat_foot_print.png). Code: `ProgressBar`, `LoadingScreen` (ILoadingView), `LoadingController` (async load + min 1.5s).
- Asmdef: `TidyMeow.Runtime` (Scripts/), `TidyMeow.Editor` (Scripts/Editor).
- Model (thuần C#): `Room` (IRoom, tính đồ đè nhau bằng polygon từ `RoomItemShapes.json`), `Box`, `Conveyor` (IConveyor), `Shelf` (IShelf), `GameSession` (IGameSession — toàn bộ luật + event).
- Services: `IItemCatalog`/`ResourcesItemCatalog` (roomitems + shapes), `ILevelProvider`/`ProceduralLevelProvider` (sinh level từ item set + zone), `IAudioService`.
- View: `RoomView` (pan/zoom như original), `ItemView`, `BoxView`, `ConveyorView`, `ShelfView`, `HudView`, `ResultPanel`. Input: `PointerInput` (ngưỡng kéo tách tap/pan, pinch, wheel).
- `GameplayController` = composition root, nối event session → view.
- Layout theo đúng `Resources/LevelScenePrefab.prefab` gốc: camera ortho 5; Hud root scale 1.5416 cách đỉnh 0.494; thùng (3 vị trí basket gốc) y -0.641; khay y -1.189 (UISprite viền/nền, khung GameplayItemFrameHalf scale 0.6485, cách 0.337); header MainHeaderBackgroundBlue sliced cao 1.535; phòng phủ kín màn hình, kéo ngang. Sprite "Half" có pivot x=1 → 2 nửa đặt cùng tại 0, nửa phải flipX.
- `SceneBuildMenu.BuildVersion`: tăng số khi sửa builder → Unity tự dựng lại scene 1 lần sau compile.
- Tái sử dụng: sprite thùng/khay gốc (GameplayBlueBox*/GameplayItemFrameHalf), âm thanh gốc. **Toàn bộ chữ trong gameplay dùng TMP font Bango Pro** (font hiển thị của game gốc) qua `TextFactory.CreateTmp`; màn Loading vẫn dùng uGUI Text Nunito.
- Lưu ý: code gốc decompile toàn stub (không dùng được logic). Level layout gốc không có → dùng procedural.
- **Thùng kiểu "Sunscreen 0/6" (2026-12-16):** mỗi thùng đòi 1 **nhóm đồ** (set id, vd 1383 = "Fruit"), món nào trong nhóm cũng được. Mặt thùng có bảng nhạt (`BoxPlateColor`) với tên nhóm + "x/3" màu xanh đậm (`BoxTextColor`); đồ bay vào miệng thùng rồi ẩn, bộ đếm +1. Tên nhóm lấy từ `Resources/I2Languages.asset` (tiếng Anh) → `Assets/_Game/Resources/ItemSetNames.json` do `ItemSetNamesExporter` sinh (menu Tidy Meow → Export Item Set Names, builder tự gọi). Level: 16 set, 8 set làm thùng (mỗi thùng 3 món khác nhau trong set), 8 set còn lại làm đồ nhiễu.
- Đã sửa lỗi animation (DOTween stub → DOTween thật). Đã test qua MCP: đồ bay vào thùng, bộ đếm tăng, thùng đầy đóng nắp rời đi, thùng mới hút đồ khớp từ kệ.
- **Quy tắc UI dialog (theo game gốc, 2026-12-16):** popup thắng/thua dựng lại theo `GameObject/LevelLoseDialog.prefab` + `LevelWinDialog.prefab` (dialog gốc dạng world-space sprite, camera ortho 5):
  - Toàn màn hình, KHÔNG có thẻ/panel; nền đen alpha 0.86 (`1x1`).
  - Tiêu đề font **Bango Pro**, 4 lớp chữ chồng nhau tạo hiệu ứng nổi khối. Thua dùng tông xanh, thắng dùng tông cam ("PERFECT!").
  - Hình minh hoạ lớn có vầng sáng `fx_glow_small` (thua: `BrokenHeartLevelEnd` + glow đỏ; thắng: thùng xanh đóng nắp + glow vàng).
  - 1 dòng mô tả chữ trắng viền xanh đậm.
  - 1 nút chính dạng pill xanh lá (`PlayButton*`, ghép 2 nửa), chữ trắng viền xanh lá; nhấn thì nhún 0.94.
  - Không hiện nút không có chức năng (chưa có nút X vì chưa có màn Home).
  - Code: `ResultPanel` (tự dựng lúc runtime từ theme), `SpriteButton`, `TextFactory.CreateTmp/CreateHeader`. Font/material TMP do `DisplayFontBuilder` tạo trong `Assets/_Game/Fonts/` từ `Resources/languagefonts/BangoPro.otf`; thông số outline/underlay copy từ `Resources/textmaterials/Bango Pro SDF - *.mat` gốc.
  - Chữ HUD: "Level N" và "x/8" màu trắng ngà viền navy (material `Hud Outline` = "Dark Blue Outline 2" gốc). Chữ trên thùng: Bango Pro màu navy, không viền, đặt trên bảng nhạt (giữ kiểu ảnh mẫu user gửi; game gốc thì chữ trắng viền navy đặt thẳng trên mặt thùng, material "Basket Text"/"Basket Counter").
- Test qua MCP: Editor không focus thì game đứng → chạy `Application.runInBackground = true` trong execute_code; màn Loading cũng kẹt vì vậy, nên Play thẳng `Gameplay.unity`.

## Trạng thái hiện tại
- [x] Init git + `.gitignore` Unity, commit & push toàn bộ project lên `main`.
- [x] Chọn hướng core mechanic: Unbox & Place + fail bằng Client Patience.
- [ ] User chốt: monetization, modifier nào, global lives hay không, bản quyền asset.
- [ ] Viết GDD 1 trang (20 level đầu, economy, vị trí ads).
- [x] Chốt gameplay Find & Pack.
- [~] Prototype Find & Pack: chạy được trong Unity, UI thùng mới (tên nhóm + đếm) đã lên; animation chạy (DOTween thật). Chưa test trên máy Android.
- [ ] Sau prototype: chỉnh zone/độ khó, UX (kính lúp chọn đồ chồng), booster, tool level.

## Rủi ro / lưu ý
- **Bản quyền asset chưa xác nhận** — asset và DLL là của game gốc. Nên để repo **private**; phải xử lý trước khi phát hành.

## Việc tiếp theo
- Chốt các câu hỏi còn mở ở trên, rồi viết GDD 1 trang.
- Prototype: 1 scene, 3 phòng, drag-snap vào bóng, tim, decoy, thùng rác, popup thắng/thua.
