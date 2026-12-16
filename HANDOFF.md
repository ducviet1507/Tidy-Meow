# HANDOFF — Tidy Meow

Ghi chú để tiếp tục làm việc trên máy khác. **Cập nhật file này mỗi khi kết thúc phiên làm việc / trước khi push.**

_Cập nhật lần cuối: 2026-12-16_

## Repo & môi trường
- Remote: https://github.com/ducviet1507/Tidy-Meow (branch `main`)
- Unity: **6000.4.0f1** (URP 17.4.0) — xem `ProjectSettings/ProjectVersion.txt`
- Target: **Android trước**
- Không dùng Git LFS (chưa có file > 50MB). Nếu thêm file > 100MB thì phải bật LFS.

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

## Trạng thái hiện tại
- [x] Init git + `.gitignore` Unity, commit & push toàn bộ project lên `main`.
- [x] Chọn hướng core mechanic: Unbox & Place + fail bằng Client Patience.
- [ ] User chốt: monetization, modifier nào, global lives hay không, bản quyền asset.
- [ ] Viết GDD 1 trang (20 level đầu, economy, vị trí ads).
- [ ] Prototype scene đầu tiên (kéo vào bóng, 3 phòng).

## Rủi ro / lưu ý
- **Bản quyền asset chưa xác nhận** — asset và DLL là của game gốc. Nên để repo **private**; phải xử lý trước khi phát hành.

## Việc tiếp theo
- Chốt các câu hỏi còn mở ở trên, rồi viết GDD 1 trang.
- Prototype: 1 scene, 3 phòng, drag-snap vào bóng, tim, decoy, thùng rác, popup thắng/thua.
