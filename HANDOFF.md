# HANDOFF — Tidy Meow

Ghi chú để tiếp tục làm việc trên máy khác. **Cập nhật file này mỗi khi kết thúc phiên làm việc / trước khi push.**

_Cập nhật lần cuối: 2026-12-14_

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

## Trạng thái hiện tại
- [x] Init git + `.gitignore` Unity, commit & push toàn bộ project lên `main`.
- [ ] Chốt core mechanic cho game mới.
- [ ] Prototype scene đầu tiên.

## Rủi ro / lưu ý
- **Bản quyền asset chưa xác nhận** — asset và DLL là của game gốc. Nên để repo **private**; phải xử lý trước khi phát hành.

## Việc tiếp theo
- Brainstorm & chốt core mechanic (đơn giản, Android).
- Dựng prototype tối thiểu dùng `roomitems` + `roombackgrounds`.
