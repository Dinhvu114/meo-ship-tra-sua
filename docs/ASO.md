# Mèo Ship Trà Sữa — Bản nháp trang App Store (ASO)

Bản nháp nội dung trang App Store cho phần ASO của môn học. Phát hành thật lên App Store nằm ngoài phạm vi (xem [SCOPE.md](SCOPE.md)), nên đây chỉ là bản mẫu để chấm điểm và dùng cho poster, bài đăng.

- Ảnh chụp màn hình thật sẽ chụp **sau khi xong đợt chỉnh UI**. Ảnh trong `docs/screenshots/` hiện tại chỉ để tham khảo bố cục.
- Icon: xem 3 phương án ở [aso/icon-concepts.html](aso/icon-concepts.html).
- Giới hạn ký tự theo App Store Connect. Số ký tự ghi trong ngoặc đã đếm sẵn (tính cả dấu tiếng Việt và khoảng trắng).

## Tên app (tối đa 30 ký tự)

| Phương án | Ký tự | Nhận xét |
|---|---|---|
| **Mèo Ship Trà Sữa: Boba Jump** | 27 | **Đề xuất.** Giữ tên gốc, thêm "Boba Jump" để người tìm bằng tiếng Anh cũng thấy, nói luôn thể loại |
| Mèo Ship Trà Sữa | 16 | Ngắn, dễ nhớ, nhưng bỏ phí 14 ký tự từ khóa |
| Mèo Ship Trà Sữa: Nhảy Mái Nhà | 30 | Thuần Việt, nhưng không có từ khóa tiếng Anh |
| Boba Cat: Mèo Ship Trà Sữa | 26 | Hợp người nước ngoài, nhưng tên tiếng Việt bị đẩy ra sau |

## Phụ đề / Subtitle (tối đa 30 ký tự)

- **Tiếng Việt (đề xuất):** `Nhảy lên mây, giao trà sữa!` (27)
- Tiếng Anh: `A cozy cat jumper with boba` (27)

## Từ khóa / Keywords (tối đa 100 ký tự)

```
cat,bubble tea,milk tea,endless,jumper,platformer,leo cao,vô tận,shipper,dễ thương,cute,cozy,arcade
```

(99 ký tự)

- Phân cách bằng dấu phẩy, không có khoảng trắng sau dấu phẩy.
- Không lặp lại từ đã có trong tên và phụ đề (mèo, trà sữa, boba, jump, nhảy, mây, giao), vì App Store đã tính các từ đó.

## Văn bản quảng cáo / Promotional text (tối đa 170 ký tự)

- **VI:** `Giúp chú mèo shipper leo từ con phố lên tận vũ trụ để giao trà sữa! Né chó, dẫm chim, chọn thẻ nâng cấp mỗi 50m. Bạn leo được bao cao?`
- **EN:** `Help a shipper cat climb from the street to outer space to deliver bubble tea! Dodge dogs, stomp pigeons and pick an upgrade every 50 m. How high can you go?`

## Mô tả / Description

### Tiếng Việt

```
Mèo Ship Trà Sữa là game nhảy lên vô tận dễ thương, chơi bằng một ngón tay.

Chú mèo shipper đội mũ bảo hiểm hồng, đeo thùng trà sữa sau lưng, nảy từ mái hiên này sang mái ngói khác để giao đơn. Càng leo cao, khung cảnh càng đổi: từ con phố, lên mái nhà lúc hoàng hôn, vượt qua những đám mây rồi ra tận vũ trụ.

CÁCH CHƠI
• Mèo tự nảy khi chạm bậc. Bạn chỉ cần giữ bên trái hoặc bên phải màn hình để lái.
• Nhặt ly trà sữa để cộng điểm.
• Né chó đi tuần và chim bồ câu đuổi theo, hoặc dẫm lên đầu chúng từ trên xuống.
• Có 3 máu. Hết máu hoặc rơi xuống là kết thúc lượt.

THẺ NÂNG CẤP
Cứ leo được 50m, chọn 1 trong 3 thẻ cho lượt chơi đó:
• Jetpack: bay thẳng lên vài giây
• Long Shield: bất tử lâu hơn sau khi bị đụng
• Double Boba: mỗi ly trà sữa được x2 điểm
• Super Jump: nảy cao hơn
• Extra Heart: thêm 1 máu tối đa và hồi 1 máu
• Boba Magnet: hút ly trà sữa ở gần
Chọn lại thẻ cũ để lên cấp. Mỗi lượt là một tổ hợp thẻ khác nhau.

Mỗi lượt chỉ 1–2 phút, hợp để chơi lúc chờ trà sữa. Phá kỷ lục của chính bạn!

Game được làm bởi một nhóm sinh viên Trường Đại học CMC, đồ án môn Lập trình game.
```

### English

```
Mèo Ship Trà Sữa ("Shipper Cat Delivers Bubble Tea") is a cute one-thumb endless jumper.

A shipper cat in a pink helmet, with a box of bubble tea on its back, bounces from awning to roof tile to make its delivery. The higher you climb, the more the world changes: from the street, to the rooftops at sunset, above the clouds and into outer space.

HOW TO PLAY
• The cat bounces by itself. Hold the left or right side of the screen to steer.
• Collect boba cups for bonus points.
• Dodge patrol dogs and chasing pigeons, or stomp on them from above.
• You have 3 hearts. Lose them all or fall, and the run is over.

UPGRADE CARDS
Every 50 m, pick 1 of 3 cards for the current run:
• Jetpack: fly straight up for a few seconds
• Long Shield: stay invincible longer after a hit
• Double Boba: every boba cup is worth x2 points
• Super Jump: bounce higher
• Extra Heart: +1 max heart and heal 1
• Boba Magnet: pull in nearby boba cups
Pick a card again to level it up. Every run is a different combo.

Each run takes 1–2 minutes, perfect while you wait for your bubble tea. Beat your own best score!

Made by a student team at CMC University for the Game Programming course.
```

Tác dụng thẻ lấy đúng theo `Assets/_Game/Scripts/Core/Upgrades.cs`. Nếu nhóm chỉnh thẻ thì sửa lại mô tả cho khớp. Không thêm tính năng mà game chưa có.

## Danh mục và độ tuổi

| Mục | Đề xuất | Lý do |
|---|---|---|
| Danh mục chính | Games | |
| Danh mục phụ (Game) | Arcade | Endless jumper, lượt chơi ngắn |
| Danh mục phụ 2 | Casual | Điều khiển một ngón, phong cách cozy |
| Độ tuổi | 4+ hoặc 9+ | Trả lời bảng câu hỏi của App Store Connect. Dẫm lên chó/chim kiểu hoạt hình: nếu chọn "Infrequent/Mild Cartoon or Fantasy Violence" thì thành 9+, nếu không thì 4+ |
| Mua trong app / Quảng cáo | Không | Nằm ngoài phạm vi |
| Thu thập dữ liệu | Có (Firebase Analytics, Crashlytics) | Phải khai báo trong App Privacy: dữ liệu chẩn đoán và dữ liệu sử dụng, không gắn với danh tính |

## Kế hoạch ảnh chụp màn hình (5 ảnh, dọc 9:16)

Chụp trên iPhone thật sau khi xong đợt chỉnh UI. Mỗi ảnh có một dòng chữ lớn phía trên, nền màu pastel cùng tông game.

| # | Ảnh thể hiện | Chữ trên ảnh (VI) | Chữ trên ảnh (EN) |
|---|---|---|---|
| 1 | Mèo đang nảy ở con phố, cầm theo thùng trà sữa, vài ly trà sữa phía trên | Ship trà sữa lên tận mây! | Deliver boba to the sky! |
| 2 | Màn chọn thẻ: 3 thẻ nâng cấp đang hiện | Mỗi 50m, chọn 1 thẻ nâng cấp | Pick an upgrade every 50 m |
| 3 | Mèo dẫm lên đầu chó, có hiệu ứng hạt | Né chó, dẫm bồ câu | Dodge dogs, stomp pigeons |
| 4 | Ghép 4 dải nền: phố, mái nhà hoàng hôn, trên mây, vũ trụ | Từ con phố ra vũ trụ | From the street to space |
| 5 | Mèo bay Jetpack, HUD hiện độ cao và kỷ lục | Bạn leo được bao cao? | How high can you climb? |

- Ảnh 1 quan trọng nhất (hiện trong kết quả tìm kiếm): phải thấy rõ con mèo và trà sữa.
- Không đưa số liệu, đánh giá hay giải thưởng không có thật lên ảnh.
- Kích thước: theo yêu cầu hiện tại của App Store Connect cho iPhone (kiểm tra lại khi xuất ảnh).

## Việc nhóm cần chốt

- [ ] Tên app (đề xuất: Mèo Ship Trà Sữa: Boba Jump)
- [ ] Icon (xem `aso/icon-concepts.html`)
- [ ] Độ tuổi 4+ hay 9+
- [ ] Rà lại mô tả nếu thẻ được chỉnh sau này
