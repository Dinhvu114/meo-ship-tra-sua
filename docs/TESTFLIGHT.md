# TestFlight cho Catship

Thầy cho điểm cộng nếu game có trên TestFlight. File này ghi: cần gì, các bước, và phần nào đã làm sẵn.

## Cần gì

| Điều kiện | Tình trạng |
|---|---|
| Tài khoản **Apple Developer Program**, 99 USD một năm. Apple ID miễn phí không dùng được TestFlight | **Chưa có**, nhóm đang ký bằng Personal Team miễn phí |
| Apple ID bật xác thực hai lớp, chủ tài khoản đủ tuổi trưởng thành, trả bằng **thẻ của chính mình** | Người đứng tên tự làm |
| Icon 1024 × 1024, tên app, bundle ID `com.cmcgameteam.meoshiptrasua` | Xong |
| Khai báo mã hóa (`ITSAppUsesNonExemptEncryption = NO`, vì game chỉ dùng HTTPS của Firebase) | Xong, tự ghi vào bản build iOS |
| Mỗi lần tải lên có số build khác nhau | Xong, truyền vào lệnh `tools/testflight.sh` |

Apple không có giá riêng cho sinh viên. Miễn phí chỉ dành cho tổ chức phi lợi nhuận, trường được công nhận và cơ quan nhà nước, và chính trường phải đăng ký.

## Chọn cách nào

1. **Hỏi thầy hoặc khoa trước**: nếu trường đã có tài khoản Apple Developer, nhờ thêm Apple ID của một bạn trong nhóm vào team đó. Không mất tiền.
2. **Một bạn đứng tên đăng ký cá nhân**, cả nhóm chia 99 USD. Tên thật của bạn đó hiện là người bán trên App Store.
3. **Không làm TestFlight**: cài thẳng từ Xcode như hiện nay (mỗi 7 ngày cài lại). Trong báo cáo ghi ở mục hạn chế.

## Các bước khi đã có tài khoản

1. Vào [developer.apple.com/programs/enroll](https://developer.apple.com/programs/enroll/) để đăng ký và trả phí. Đợi email xác nhận.
2. Trong Xcode: **Settings → Accounts**, đăng nhập Apple ID đó. Chép **Team ID** ở [developer.apple.com/account](https://developer.apple.com/account) (mục Membership details). Không đưa Team ID lên GitHub.
3. Vào [App Store Connect](https://appstoreconnect.apple.com) → **Apps → + → New App**: nền tảng iOS, tên `Catship`, ngôn ngữ chính Tiếng Việt, chọn bundle ID ở trên, SKU tùy ý (ví dụ `catship-01`).
   - Nếu báo bundle ID đã có người dùng: App ID tạo bằng tài khoản miễn phí hết hạn sau 7 ngày. Đợi hết hạn, hoặc đổi bundle ID trong Player Settings (khi đó phải tạo lại app iOS trong Firebase).
4. Ở thư mục dự án, đóng Unity rồi chạy:

   ```bash
   tools/testflight.sh TEAM_ID 1
   ```

   Lần sau tăng số cuối: 2, 3, 4… Lệnh này build game, ký và tải lên App Store Connect.
5. Trong App Store Connect → **Catship → TestFlight**, đợi bản build xử lý xong.
6. Mời người thử:
   - **Nội bộ** (tối đa 100 người, là thành viên trong App Store Connect): dùng được ngay, không cần Apple duyệt.
   - **Bên ngoài** (tối đa 10.000 người, mời bằng email hoặc link công khai): bản build đầu tiên phải qua Apple duyệt. Điền phần Test Information trước: mô tả bên dưới, email nhận góp ý.
7. Người thử cài app **TestFlight** từ App Store, mở lời mời rồi bấm Install. Mỗi bản build dùng được 90 ngày.

## Nội dung điền sẵn cho mục Test Information

**Beta App Description**

> Catship (Mèo Ship Trà Sữa) là game leo tầng vô tận. Bạn lái chú mèo shipper mang trà sữa lên cao, né chó và chim bồ câu, cứ 50 m chọn một thẻ nâng cấp. Giữ nửa trái hoặc nửa phải màn hình để lái.

**What to Test**

> Chơi vài lượt rồi cho nhóm biết: điều khiển có dễ không, game có khó quá không, có chỗ nào giật, treo hoặc thoát đột ngột không.

## Ghi vào báo cáo

Chỉ ghi "đã phát hành qua TestFlight" khi đã mời được người thử. Khi đó thêm: số build, số người đã cài, số lần chạy và số lần crash (xem trong TestFlight → bản build).

## Nguồn

Đọc ngày 23/12/2026 trên trang của Apple: [Developer account overview](https://developer.apple.com/support/compare-memberships/), [Enrollment](https://developer.apple.com/support/enrollment/), [Fee waiver](https://developer.apple.com/help/account/membership/fee-waivers/), [TestFlight](https://developer.apple.com/testflight/), [TestFlight overview](https://developer.apple.com/help/app-store-connect/test-a-beta-version/testflight-overview/).
