# Mèo Ship Trà Sữa — Kế hoạch Playtest #1

Playtest lần 1 với bạn cùng lớp (tuần 2). Kết quả dùng để sửa game ở tuần 3 và đưa vào báo cáo cuối kỳ.

## Mục tiêu

- Người mới chơi có tự hiểu cách điều khiển (giữ trái/phải) mà không cần ai giải thích không.
- Người chơi có hiểu thẻ nâng cấp (mỗi 50m chọn 1 trong 3) và chọn thẻ có lý do không.
- Một lượt chơi kéo dài bao lâu, chết ở đâu, chết vì gì (rơi, chó, chim).
- Độ khó có hợp lý không: quá dễ, quá khó hay vừa.
- Game có crash, treo hoặc lỗi hiển thị trên máy thật không.
- Người chơi có muốn chơi lại không.

## Ai tham gia

- 5–10 bạn cùng lớp, càng ít người đã xem game trước càng tốt.
- Cố gắng có cả người hay chơi game và người ít chơi.
- Mỗi buổi 1 người chơi, 1 người của nhóm quan sát và ghi chép.

## Chuẩn bị

- [ ] Bản build mới nhất trên `main`, đã cài trên iPhone của nhóm (cài bằng cáp qua Xcode, xem README mục "Run on your iPhone").
- [ ] TestFlight chỉ dùng được nếu nhóm có tài khoản Apple Developer trả phí. Nhóm đang ký bằng Personal Team miễn phí, nên mặc định: người chơi dùng iPhone của nhóm. Khi có tài khoản, làm theo [TESTFLIGHT.md](TESTFLIGHT.md).
- [ ] Bản build ký bằng Apple ID miễn phí hết hạn sau 7 ngày: cài lại trong vòng 1 ngày trước buổi playtest.
- [ ] Xóa kỷ lục cũ trên máy (PlayerPrefs `best_score`) để mỗi người bắt đầu từ 0.
- [ ] Sạc đầy pin, bật âm lượng vừa phải, tắt thông báo (chế độ Tập trung).
- [ ] In hoặc mở sẵn bảng kết quả (cuối file này) và link Google Form.

## Một buổi playtest diễn ra thế nào (khoảng 15 phút)

1. **Giới thiệu (1 phút):** "Đây là game nhóm mình làm. Bạn cứ chơi tự nhiên, không có đúng sai. Vừa chơi vừa nói ra suy nghĩ thì càng tốt."
2. **Chơi (10 phút):** đưa máy ở màn hình Menu. Không hướng dẫn, không gợi ý, không trả lời câu hỏi về cách chơi. Nếu người chơi bị kẹt quá 1 phút thì ghi lại rồi mới giúp.
3. **Người quan sát ghi chép** (xem mục dưới), bấm giờ từng lượt.
4. **Điền form (3–4 phút):** người chơi tự điền Google Form, người quan sát không nhìn.
5. **Hỏi nhanh (1 phút):** "Lúc nào bạn thấy khó chịu nhất?" "Bạn sẽ kể game này với bạn bè thế nào?"

## Cần quan sát và ghi lại

| Nội dung | Ghi gì |
|---|---|
| Thời gian mỗi lượt | Bấm giờ từ lúc bấm Play đến Game Over |
| Số lượt chơi trong 10 phút | Đếm số lần Retry |
| Cái chết | Độ cao lúc chết và nguyên nhân: rơi, chó, chim |
| Chỗ bị bối rối | Lúc nào người chơi dừng lại, hỏi, hoặc bấm sai |
| Điều khiển | Có tự hiểu giữ nửa trái/phải không, mất bao lâu |
| Thẻ nâng cấp | Có đọc thẻ không, chọn nhanh hay lâu, có hiểu thẻ vừa chọn làm gì không |
| Dẫm địch | Có tự phát hiện dẫm lên đầu chó/chim được không |
| Phản ứng | Cười, kêu, bỏ máy xuống, đòi chơi tiếp... |
| Lỗi kỹ thuật | Crash, treo, giật, chữ bị che, âm thanh lỗi (ghi thời điểm) |

Ghi đúng điều đã thấy, không ghi suy đoán. Ví dụ: "Lượt 2, 80m, đứng yên 5 giây ở màn chọn thẻ" thay vì "không hiểu thẻ".

## Form góp ý (10 câu)

| # | Câu hỏi | Loại |
|---|---|---|
| 1 | Bạn hiểu cách điều khiển nhanh đến mức nào? | Thang 1–5 (1 = rất khó hiểu, 5 = hiểu ngay) |
| 2 | Độ khó của game thế nào? | Thang 1–5 (1 = quá dễ, 3 = vừa, 5 = quá khó) |
| 3 | Điều khiển mèo có mượt và chính xác không? | Thang 1–5 |
| 4 | Bạn có hiểu mỗi thẻ nâng cấp làm gì không? | Thang 1–5 |
| 5 | Thẻ nâng cấp nào bạn thích nhất? Vì sao? | Chọn 1 (Jetpack, Long Shield, Double Boba, Super Jump, Extra Heart, Boba Magnet, Chưa chọn thẻ nào) + câu trả lời ngắn |
| 6 | Bạn thấy hình ảnh và âm thanh thế nào? | Thang 1–5 |
| 7 | Bạn có muốn chơi lại không? | Thang 1–5 (1 = không, 5 = rất muốn) |
| 8 | Lúc nào trong game bạn thấy khó chịu hoặc bối rối nhất? | Câu trả lời mở |
| 9 | Bạn thích điều gì nhất ở game? | Câu trả lời mở |
| 10 | Nếu được sửa một điều, bạn sẽ sửa gì? | Câu trả lời mở |

## Danh sách câu hỏi để dán vào Google Form

```
Mèo Ship Trà Sữa – Góp ý Playtest #1

Tên (hoặc biệt danh):
Bạn chơi game trên điện thoại bao nhiêu? (Gần như không / Thỉnh thoảng / Hằng ngày)

1. Bạn hiểu cách điều khiển nhanh đến mức nào? (1 = rất khó hiểu, 5 = hiểu ngay)
2. Độ khó của game thế nào? (1 = quá dễ, 3 = vừa, 5 = quá khó)
3. Điều khiển mèo có mượt và chính xác không? (1 = rất tệ, 5 = rất tốt)
4. Bạn có hiểu mỗi thẻ nâng cấp làm gì không? (1 = không hiểu, 5 = hiểu rõ)
5. Thẻ nâng cấp nào bạn thích nhất? (Jetpack / Long Shield / Double Boba / Super Jump / Extra Heart / Boba Magnet / Chưa chọn thẻ nào)
5b. Vì sao bạn thích thẻ đó?
6. Bạn thấy hình ảnh và âm thanh thế nào? (1 = rất tệ, 5 = rất đẹp/hay)
7. Bạn có muốn chơi lại không? (1 = không, 5 = rất muốn)
8. Lúc nào trong game bạn thấy khó chịu hoặc bối rối nhất?
9. Bạn thích điều gì nhất ở game?
10. Nếu được sửa một điều, bạn sẽ sửa gì?
```

Gợi ý cài đặt form: câu 1–4, 6, 7 dùng "Linear scale" 1–5; câu 5 dùng "Multiple choice"; câu 5b, 8–10 dùng "Paragraph". Không bắt buộc nhập email.

## Bảng kết quả

| Tester | Thiết bị | Độ cao cao nhất (m) | Thời gian lượt TB | Số lượt | Crash/treo | Vấn đề lớn nhất |
|---|---|---|---|---|---|---|
| T1 | | | | | | |
| T2 | | | | | | |
| T3 | | | | | | |
| T4 | | | | | | |
| T5 | | | | | | |
| T6 | | | | | | |
| T7 | | | | | | |
| T8 | | | | | | |

Dùng mã T1, T2... thay cho tên thật khi đưa vào báo cáo.

## Sau buổi playtest

- Gom các vấn đề giống nhau, đếm bao nhiêu người gặp.
- Xếp ưu tiên: crash/treo → không hiểu cách chơi → độ khó → hình ảnh/âm thanh.
- Mỗi vấn đề cần sửa thành một task trên bảng việc, có người phụ trách.
- Ghi tóm tắt (3–5 điểm chính + số liệu trung bình) vào báo cáo cuối kỳ và so sánh với Playtest #2 ở tuần 3.
