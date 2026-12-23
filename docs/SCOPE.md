# Mèo Ship Trà Sữa — Phạm vi game (Scope)

Game là gì, 3 tuần làm những gì, và những gì cố tình không làm.
Tính năng nào không có trong mục **Trong phạm vi** thì hỏi cả nhóm trước khi làm.

## Ý tưởng

Một chú mèo nhảy lên các mái nhà trên phố Việt Nam để giao trà sữa, né chó và chim.
Chỉ cần lái trái/phải, mỗi lượt chơi 1–2 phút. Cứ leo được 50m, game tạm dừng để người chơi chọn 1 trong 3 thẻ nâng cấp (nhảy cao hơn, thêm máu, bay jetpack...) rồi chơi tiếp. Thẻ chỉ có tác dụng trong lượt đó, lượt mới bắt đầu lại từ đầu.

- **Thể loại:** 2D endless vertical jumper (nhảy lên vô tận), phong cách cozy, nâng cấp kiểu roguelite
- **Nền tảng:** iOS (iPhone), màn hình dọc 9:16
- **Engine:** Unity 6 (`6000.6.11f1`), C#
- **Nhóm:** 4 người (Gameplay Lead, Systems Engineer, Artist & UX, Producer)
- **Thời gian:** 3 tuần, kết thúc bằng demo, báo cáo, slide và vấn đáp

## Vòng lặp chơi

1. Bấm **Play** ở menu.
2. Mèo tự nảy lên khi chạm bậc. Người chơi chỉ lái sang trái hoặc phải.
3. Leo càng cao càng tốt, nhặt ly trà sữa, né hoặc dẫm lên địch.
4. Hết 3 máu hoặc rơi xuống dưới màn hình: **Game Over**, bấm **Retry** để chơi lại.
5. Phá kỷ lục điểm (độ cao lớn nhất + điểm thưởng trà sữa).

## Luật chơi (đúng như bản hiện tại)

| Thành phần | Luật |
|---|---|
| Điều khiển | Phím A/D hoặc ←/→, hoặc giữ nửa trái/phải màn hình |
| Mép màn hình | Mèo bị chặn ở mép, không đi xuyên sang bên kia |
| Camera | Chỉ đi lên. Rơi xuống dưới camera là thua |
| Máu | 3 máu. Bị đụng mất 1 máu, bị đẩy lùi và bất tử 1 giây |
| Chó | Đi tuần trên một bậc |
| Chim | Bay ngang đuổi theo mèo |
| Dẫm địch | Đáp lên đầu địch từ trên xuống thì địch chết và mèo nảy lên |
| Ly trà sữa | Cộng điểm thưởng |
| Điểm | Độ cao lớn nhất + điểm thưởng. Kỷ lục được lưu trên máy và gửi lên bảng xếp hạng online |

## Trong phạm vi

### Tuần 1: phần lõi của game (đã xong)
- Di chuyển, điều khiển cảm ứng, máu, đẩy lùi
- Bậc nhảy, sinh bậc vô tận, camera đi theo (đã chỉnh khoảng cách sau lần playtest đầu)
- AI địch: chó đi tuần, chim đuổi, dẫm địch
- Menu, HUD có thanh máu, màn Game Over, kỷ lục
- Âm thanh và nhạc tạm
- Bản build đầu tiên chạy trên iPhone thật
- Repo GitHub, README và quy trình Git cho nhóm

### Tuần 2: làm game vui và đẹp
- **Thẻ nâng cấp:** mỗi 50m chọn 1 trong 3, có tác dụng ngay, hết lượt thì mất. Đây là ý tưởng chính của game.
- Hình ảnh thật: mèo, địch, bậc nhảy, nền, giao diện
- Âm thanh và nhạc thật thay cho âm thanh tự tạo
- URP 2D, hiệu ứng hạt, rung màn hình, co giãn khi nảy
- Chỉnh sửa UI/UX cho đẹp và dễ dùng
- Firebase Crashlytics và Analytics (tỉ lệ không crash, thời gian chơi, tỉ lệ quay lại)
- Playtest lần 1 với bạn cùng lớp
- Bản mẫu ASO (icon, ảnh chụp màn hình, mô tả) và kế hoạch marketing / sự kiện ở trường

### Tuần 3: làm game ổn định và thuyết trình
- Playtest lần 2 và sửa lỗi
- Hiệu năng và độ ổn định (mục tiêu: không crash, không treo)
- **Bảng xếp hạng online** (yêu cầu của thầy): so điểm cao nhất giữa các người chơi, mỗi người một dòng gồm biệt danh và điểm. Không có mạng vẫn chơi bình thường
- Báo cáo cuối kỳ, slide, tập vấn đáp

## Ngoài phạm vi

- Phát hành lên App Store hoặc có người chơi thật
- Bản Android
- Chơi nhiều người, tài khoản có mật khẩu (bảng xếp hạng chỉ dùng tài khoản ẩn danh tự tạo)
- Mua trong game và quảng cáo: đã có kế hoạch trong [BUSINESS.md](BUSINESS.md), nhưng không làm trong phiên bản này
- Chế độ cốt truyện hoặc màn chơi thiết kế tay (màn chơi vô tận và tự sinh)
- Thêm loại địch ngoài chó và chim

## Làm thêm (chỉ khi xong tuần 2 sớm)

- Mưa làm chướng ngại thời tiết (có nhắc trong ý tưởng, chưa lên kế hoạch)
- Thêm thẻ nâng cấp
- Firebase Remote Config để chỉnh thông số mà không cần build lại

## Cách chấm điểm

| Phần | Tỉ trọng | Nội dung |
|---|---|---|
| Code | 50% | Câu hỏi "cái gì" và "như thế nào" về code của nhóm, kiểm thử UI/UX |
| Sản phẩm | 50% | Độ ổn định (tỉ lệ crash ≤ 0.02, treo máy), giữ chân và tương tác người chơi, SEO, marketing sự kiện, ASO |

Các yêu cầu tối thiểu của đề (menu chính và thanh máu, nhân vật điều khiển được, vật lý cơ bản, âm thanh, AI địch,
chạy được trên thiết bị) đều đã đạt trong tuần 1. Xem bảng đối chiếu trong [TASKS.md](TASKS.md).

## Tài liệu liên quan

- [ARCHITECTURE.md](ARCHITECTURE.md): cấu trúc code và các API public
- [TASKS.md](TASKS.md): bảng việc tuần 1, rủi ro, việc chuyển sang tuần 2
- Bảng việc của nhóm: Google Sheet "Mèo Ship Trà Sữa – Task Board"
