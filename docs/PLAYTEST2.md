# Mèo Ship Trà Sữa — Kế hoạch Playtest #2

Playtest lần 2 (tuần 3). Cách mời người chơi, chuẩn bị máy, 5 bước của một buổi và bảng quan sát giống hệt [Playtest #1](PLAYTEST.md).
File này chỉ ghi phần khác: đã đổi gì, đo gì trên iPhone, và bảng so sánh hai lần.

## Mục tiêu

- Biết các thay đổi ở tuần 3 có làm game tốt hơn không.
- Có số đo thật trên iPhone (FPS, bộ nhớ, crash) để điền vào báo cáo và slide.
- Tìm 1–2 lỗi đáng sửa nhất trước khi nộp.

## Đã đổi gì từ lần 1

| Thay đổi | Cần để ý | Câu trong form |
|---|---|---|
| Lái bằng hai ngón cái: mèo theo ngón chạm sau cùng | Còn ai kêu "bấm mà mèo không quay" không | 3 |
| Game chạy 60 FPS thay vì 30 | Có thấy mượt hơn không | 3 |
| Hàng thẻ và bảng Game Over nằm gọn trong màn hình | Có đọc hết chữ trên thẻ không | 4 |
| Bệ ở đầu lượt đúng bề rộng thiết kế, trước đó rộng gần gấp đôi | Đầu lượt khó hơn một chút: có nhiều người chết dưới 50 m không | 2 |

## Phần A. Đo trên iPhone (khoảng 10 phút, làm trước khi mời người chơi)

1. Cài bản mới nhất trên `main` lên iPhone (README, mục "Run on your iPhone"). Trong Xcode mở **Product → Scheme → Edit Scheme → Run → Info** và kiểm tra Build Configuration là **ReleaseForRunning** (mặc định). Bản Debug chạy chậm hơn nên số đo sẽ sai.
2. Cắm cáp, mở khóa iPhone, chạy lệnh này trong Terminal (thay `TEN_IPHONE` bằng tên máy, xem bằng `xcrun devicectl list devices`):

   ```bash
   xcrun devicectl device process launch --device "TEN_IPHONE" --terminate-existing --console -e '{"MEOSHIP_ARGS":"-autoplay -autoplaySeconds 62 -touchTest"}' com.cmcgameteam.meoshiptrasua
   ```

   Hoặc trong Edit Scheme, tab **Arguments**, thêm biến môi trường (Environment Variables) `MEOSHIP_ARGS` với giá trị `-autoplay -autoplaySeconds 62 -touchTest` rồi bấm Run. Trên iOS, tham số dòng lệnh không tới được code C# nên bot đọc từ biến này.
3. Bot tự chơi khoảng 1 phút rồi tự thoát game. **Không chạm vào máy trong lúc đo**: thoát ra màn hình chính vài giây là game ghi một khung hình dài vài giây. Trong log, tìm các dòng bắt đầu bằng `[AutoPilot]`.
4. Mở game bằng cách chạm vào icon như bình thường thì bot không chạy, không cần cài lại.

Kết quả ngày 23/12/2026, iPhone 13 (`iPhone14,5`), bản release:

| Số đo | Dòng log | Mac, bản release (2 lần) | iPhone 13, bản release (2 lần) |
|---|---|---|---|
| FPS trung bình | `PERF avgFps` | 59,8 và 59,7 | 59,7 và 59,7 |
| Số khung chậm hơn 30 FPS | `PERF slowerThan30fps` | 2 / 3.391 và 2 / 3.373 | 4 / 3.400 và 5 / 3.400 |
| Khung lâu nhất | `PERF max` | 177 và 243 ms | 84 và 67 ms |
| Bộ nhớ đầu lượt 1 → các lượt sau | `MEMORY allocated` | 143 → 165 MB, tới lượt 4 vẫn 165 | 77 → 103 MB, tới lượt 9 vẫn 103 |
| Lỗi | `SUMMARY errors` | 0 và 0 | 0 và 0 |
| Bề rộng bệ (thiết kế 1,12–2,00) | `PLATFORMS` | PASS, 1,24–2,00 | PASS, 1,32–1,99 |
| Hai ngón tay | `TOUCH` | PASS | PASS |

Lần chạy đầu tiên trên iPhone bị bỏ: giữa lúc đo có người đưa game xuống nền khoảng 2,7 giây (log có `applicationDidEnterBackground`).

### Kiểm tra bằng tay trên iPhone

- [ ] Tim, điểm, số ly không bị tai thỏ che.
- [ ] Đang giữ bên trái, chạm thêm bên phải: mèo quay sang phải ngay.
- [ ] Nghe đủ 6 tiếng (nảy, nhặt, dẫm, trúng đòn, thua, chọn thẻ) và nhạc nền, không tiếng nào quá to.
- [ ] Nút loa tắt và bật được cả tiếng lẫn nhạc.
- [ ] Đang chơi, về màn hình chính rồi mở lại game: không bị chết oan, không mất tiếng.
- [ ] Chơi và bấm Retry 10 lần liên tiếp: không giật dần, không crash.
- [x] Mở Firebase sau vài giờ: có `game_start`, `game_over`, `upgrade_picked` (xem ngày 23/12/2026: đủ cả ba, gửi từ iPhone 13; Crashlytics chưa có crash nào).

## Phần B. Mời người chơi

- 5–10 bạn. Tốt nhất có vài bạn đã chơi lần 1 và vài bạn chưa chơi bao giờ.
- Dùng lại **đúng 10 câu** của [form lần 1](PLAYTEST.md#form-góp-ý-10-câu) để so sánh được, đổi tiêu đề thành "Góp ý Playtest #2".
- Thêm câu 11: "Bạn đã chơi bản trước chưa? Nếu rồi, bản này khác thế nào?" (câu trả lời mở, không bắt buộc).

| Tester | Đã chơi lần 1? | Độ cao cao nhất (m) | Thời gian lượt TB | Số lượt | Số lần chết dưới 50 m | Crash/treo | Vấn đề lớn nhất |
|---|---|---|---|---|---|---|---|
| T1 | | | | | | | |
| T2 | | | | | | | |
| T3 | | | | | | | |
| T4 | | | | | | | |
| T5 | | | | | | | |
| T6 | | | | | | | |
| T7 | | | | | | | |
| T8 | | | | | | | |

## So sánh hai lần

Điểm trung bình của các câu thang 1–5. Chỉ điền số có thật từ form. Lần nào chưa làm thì để trống và nói rõ trong báo cáo.

| Câu | Lần 1 | Lần 2 |
|---|---|---|
| Số người trả lời | | |
| 1. Hiểu cách điều khiển | | |
| 2. Độ khó (3 là vừa) | | |
| 3. Điều khiển mượt và chính xác | | |
| 4. Hiểu thẻ nâng cấp | | |
| 6. Hình ảnh và âm thanh | | |
| 7. Muốn chơi lại | | |
| Tỉ lệ crash = số lượt crash / tổng số lượt (yêu cầu ≤ 0,02) | | |

Dưới 10 người thì viết "3 trong 7 bạn", đừng viết phần trăm.

## Sau buổi chơi

- Chọn tối đa 2 vấn đề nhiều người gặp nhất để sửa, vì gần hạn nộp. Phần còn lại ghi vào mục hướng phát triển của báo cáo.
- Điền số vào slide "Số đo hiệu năng và độ ổn định", chương kiểm thử của báo cáo, và câu 41 trong [bộ câu hỏi vấn đáp](QA.md).
