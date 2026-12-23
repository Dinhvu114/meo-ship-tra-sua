# Gói TestFlight của Catship

Thầy cho điểm cộng nếu nhóm chuẩn bị gói TestFlight. Theo ý thầy, nhóm **chỉ chuẩn bị gói**: không trả phí tài khoản Apple Developer và không tải lên.

## Gói gồm gì

Nằm trong `Builds/TestFlight/` (thư mục này không đưa lên GitHub):

| File | Dùng để làm gì |
|---|---|
| `Catship.xcarchive` | Bản đóng gói của Xcode, kèm file dSYM để đọc báo cáo crash. Khi có tài khoản trả phí, đây là file được tải lên TestFlight |
| `Catship-2.ipa` | App đã ký, cài được lên iPhone đã đăng ký với nhóm |

File `.ipa` có tên tài khoản ký và mã máy iPhone của nhóm. Chỉ gửi riêng cho thầy, không đăng công khai.

## Tạo gói

Cần: máy Mac có Xcode đã đăng nhập Apple ID (miễn phí cũng được), và file `Assets/GoogleService-Info.plist` (xem README). Đóng Unity rồi chạy:

```bash
tools/testflight.sh TEAM_ID 2
```

- `TEAM_ID`: 10 ký tự sau `OU=` khi chạy lệnh dưới. Không đưa mã này lên GitHub.
- `2`: số build. Mỗi lần tạo gói mới thì tăng lên 3, 4, 5…

```bash
security find-certificate -c "Apple Development" -p | openssl x509 -noout -subject
```

Mất khoảng 3 phút. Sau khi game đổi giao diện hoặc thêm tính năng, chạy lại để gói chứa bản mới nhất.

## Gói đã đạt điều kiện của Apple chưa

Kiểm ngày 23/12/2026 trên gói của phiên bản 1.0, số build 2 (bản có giao diện mới và bảng xếp hạng):

| Điều kiện | Trong gói | Đạt |
|---|---|---|
| Build bằng Xcode 26 trở lên với iOS 26 SDK; từ tháng 4/2027 là iOS 27 SDK | Xcode 27.3, iOS 27.3 SDK | Có |
| Chạy từ iOS 13 trở lên; từ tháng 4/2027 là iOS 15 | iOS 15.0 | Có |
| Có khai báo quyền riêng tư của các thư viện Apple liệt kê (Firebase, GoogleUtilities, nanopb, UnityFramework…) | 16 khai báo của Firebase và thư viện đi kèm, 2 của Unity | Có |
| Khai lý do khi dùng ngày sửa file, giờ khởi động máy, dung lượng ổ đĩa, UserDefaults | Game dùng cả 4 nhóm, đã khai cả 4 | Có |
| Khai báo mã hóa | `ITSAppUsesNonExemptEncryption = NO`, vì game chỉ dùng HTTPS của Firebase | Có |
| Icon 1024 × 1024, không trong suốt | Có trong gói | Có |
| Chữ ký hợp lệ | `codesign --verify` không báo lỗi ở cả hai file | Có |
| dSYM khớp với app (để đọc báo cáo crash) | Trùng mã UUID ở app và `UnityFramework` | Có |

Chưa kiểm được: bước quét của App Store Connect, vì bước đó chỉ chạy khi tải lên bằng tài khoản trả phí.

## Nếu sau này muốn tải lên

1. Cần tài khoản **Apple Developer Program**, 99 USD một năm, hoặc được một team đã có tài khoản thêm vào.
2. Trong [App Store Connect](https://appstoreconnect.apple.com) → **Apps → + → New App**: nền tảng iOS, tên `Catship`, bundle ID `com.cmcgameteam.meoshiptrasua`.
3. Chạy `tools/testflight.sh TEAM_ID 3 --upload` với Team ID của tài khoản trả phí.
4. **Catship → TestFlight**: điền Test Information bên dưới rồi mời người thử. Nhóm nội bộ (tối đa 100 người) dùng được ngay. Nhóm bên ngoài (tối đa 10.000 người) phải đợi Apple duyệt bản đầu tiên. Mỗi bản dùng được 90 ngày.

## Nội dung điền sẵn cho mục Test Information

**Beta App Description**

> Catship (Mèo Ship Trà Sữa) là game leo tầng vô tận. Bạn lái chú mèo shipper mang trà sữa lên cao, né chó và chim bồ câu, cứ 50 m chọn một thẻ nâng cấp. Giữ nửa trái hoặc nửa phải màn hình để lái.

**What to Test**

> Chơi vài lượt rồi cho nhóm biết: điều khiển có dễ không, game có khó quá không, có chỗ nào giật, treo hoặc thoát đột ngột không.

## Ghi vào báo cáo

Ghi "đã chuẩn bị gói TestFlight, chưa tải lên". Không ghi "đã phát hành qua TestFlight", vì chưa có người thử nào cài qua TestFlight.

## Nguồn

Đọc ngày 23/12/2026 trên trang của Apple: [Upcoming requirements](https://developer.apple.com/news/upcoming-requirements/), [Các API phải khai lý do](https://developer.apple.com/documentation/bundleresources/app-privacy-configuration/nsprivacyaccessedapitypes/nsprivacyaccessedapitype), [Submitting](https://developer.apple.com/ios/submit/), [Third-party SDK requirements](https://developer.apple.com/support/third-party-SDK-requirements/), [Developer account overview](https://developer.apple.com/support/compare-memberships/), [TestFlight](https://developer.apple.com/testflight/).
