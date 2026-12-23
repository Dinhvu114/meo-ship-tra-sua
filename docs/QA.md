# Mèo Ship Trà Sữa — Bộ câu hỏi vấn đáp

Phần code chiếm 50% điểm. Thầy hỏi "cái gì" và "như thế nào", và bạn nào cũng có thể bị hỏi về phần của bạn khác.
Câu trả lời dưới đây viết theo code trên `main` ngày 22/12/2026. Code đổi thì sửa lại file này.

## 1. Cách tập

Trả lời mỗi câu theo ba bước: **nó làm gì**, **nằm ở hàm nào và chạy lúc nào**, **vì sao chọn cách đó**.
Nói bằng lời của mình, đừng học thuộc. Không biết thì nói không biết rồi mở code ra tìm, thầy sẽ đánh giá cao hơn là đoán.

| Phần code | Người làm chính | Buổi 1 giải thích | Buổi 2 giải thích |
|---|---|---|---|
| Mèo và điều khiển (`Player/`) | [Tên A] | B | C |
| Bệ, camera, nền, hiệu ứng (`World/`) | [Tên B] | C | D |
| Kẻ địch, thẻ nâng cấp (`Enemies/`, `Core/Upgrades.cs`) | [Tên C] | D | A |
| Luồng game, giao diện, âm thanh, Firebase, bảng xếp hạng (`UI/`, `Audio/`, `Analytics/`, `Online/`) | [Tên D] | A | B |

- **Trước buổi 1 (30 phút):** mỗi bạn đọc phần của mình và mở từng hàm được nhắc tới bên dưới.
- **Buổi 1 (60 phút):** mỗi phần 15 phút. Người giải thích mở code và nói, người làm chính chỉ sửa khi sai.
- **Buổi 2 (60 phút):** đổi người theo bảng. Người hỏi chọn câu bất kỳ, kể cả câu ở mục 4 và mục 5.
- **Trước hôm bảo vệ:** chạy thử cả bài nói với slide một lần, bấm giờ.

## 2. Bản đồ code

Tất cả nằm trong `Assets/_Game/Scripts/`. Game chỉ có một scene là `Main.unity`.

| Thư mục | File | Việc |
|---|---|---|
| `Core/` | `GameEvents.cs` | 9 sự kiện chung để các phần nói chuyện với nhau |
| | `Upgrades.cs` | 6 thẻ nâng cấp, cấp hiện tại và tác dụng của từng thẻ |
| `Player/` | `PlayerInputReader.cs` | Đọc bàn phím, cảm ứng, chuột, trả về -1, 0 hoặc 1 |
| | `PlayerController.cs` | Di chuyển, nảy, jetpack, bị đẩy lùi |
| | `PlayerHealth.cs` | Tim, bất tử, chết |
| | `PlayerSkin.cs` | Chọn 1 trong 4 hình của mèo |
| `World/` | `PlatformSpawner.cs`, `Platform.cs` | Sinh bệ, 3 loại bệ |
| | `Collectible.cs` | Ly trà sữa |
| | `CameraFollow.cs` | Camera chỉ đi lên, rung màn hình |
| | `ZoneBackground.cs`, `GameArt.cs` | Nền và hình theo độ cao |
| | `GameFx.cs` | Hạt bụi, lấp lánh, sao, mảnh bìa, lửa |
| `Enemies/` | `EnemyBase.cs` | Luật dẫm và trúng đòn chung |
| | `PatrolEnemy.cs`, `ChaserEnemy.cs` | Chó tuần tra, chim đuổi |
| | `EnemySpawner.cs` | Quyết định bệ nào có địch |
| `UI/` | `GameManager.cs` | Trạng thái Menu, Playing, GameOver |
| | `UIManager.cs` | Dựng và cập nhật mọi màn hình |
| | `PhoneStage.cs`, `UIFactory.cs` | Đặt hình cho vừa mọi cỡ máy, nút và chữ dùng chung |
| | `ScoreManager.cs` | Điểm và kỷ lục |
| | `LeaderboardPanel.cs` | Màn hình bảng xếp hạng, đổi biệt danh |
| `Online/` | `LeaderboardClient.cs` | Bảng xếp hạng: điểm nào chưa gửi, gửi, tải danh sách |
| | `Ranking.cs`, `Nickname.cs` | Tính hạng, làm sạch biệt danh |
| | `FirestoreBackend.cs` | Gọi máy chủ Firebase bằng `UnityWebRequest` |
| `Audio/` | `AudioManager.cs` | Phát 6 tiếng và 1 bản nhạc |
| `Analytics/` | `FirebaseService.cs` | Gửi số liệu và lỗi, chỉ trên iPhone |
| `Debug/` | `AutoPilot.cs`, `LeaderboardBot.cs` | Bot tự chơi và tự bấm thử bảng xếp hạng |

## 3. Câu hỏi theo phần

### 3.1 Luồng game và sự kiện

**1. Game có những trạng thái nào, ai được đổi trạng thái?**
`Menu`, `Playing`, `GameOver`. Chỉ `GameManager.SetState` đổi trạng thái, rồi báo cho mọi nơi bằng `GameEvents.RaiseGameStateChanged`.

**2. Bấm Retry thì chuyện gì xảy ra?**
`GameManager.Restart` đặt cờ `skipMenuOnLoad = true` rồi tải lại scene. Cờ là biến `static` nên không mất khi scene tải lại. `GameManager.Start` thấy cờ thì vào thẳng `Playing`, bỏ qua Menu.

**3. Vì sao tải lại cả scene mà không đặt lại từng biến?**
Mọi object về đúng trạng thái đầu, không sợ quên một biến nào. Đổi lại phải tải lại, nhưng scene nhỏ nên nhanh. Riêng cấp thẻ là `static` nên `GameManager.Awake` phải gọi `Upgrades.ResetAll`.

**4. `GameEvents` là gì, vì sao dùng?**
Là lớp `static` chứa các `event` của C#. Nơi phát không cần biết ai đang nghe. Ví dụ `Collectible` phát `CollectiblePicked`, còn `ScoreManager`, `UIManager`, `AudioManager`, `GameFx` tự nghe. Nhờ vậy thêm hiệu ứng mới không phải sửa `Collectible`.

**5. Quên hủy đăng ký sự kiện thì sao?**
Sự kiện là `static` nên sống qua lần tải scene. Object cũ đã bị hủy vẫn bị gọi, gây lỗi `MissingReferenceException` và giữ bộ nhớ. Vì vậy lớp nào cũng đăng ký trong `OnEnable` và hủy trong `OnDisable`.

**6. Vì sao Game Over hiện chậm một chút sau khi chết?**
`GameManager.GameOverAfterDelay` chờ 0,6 giây để người chơi thấy mèo chết. Nó dùng `WaitForSecondsRealtime` nên không phụ thuộc `Time.timeScale`.

### 3.2 Mèo và điều khiển

**7. Game đọc điều khiển thế nào?**
`PlayerInputReader.ReadHorizontal` đọc bàn phím, rồi cảm ứng, rồi chuột. Với cảm ứng, chạm nửa trái màn hình là -1, nửa phải là 1. Mèo tự nảy, người chơi chỉ lái.

**8. Hai ngón cùng chạm thì theo ngón nào?**
Theo ngón chạm sau cùng còn đang giữ, là ngón có `touchId` lớn nhất (`TryGetNewestTouch`). Bản cũ luôn theo ngón đầu tiên nên chạm thêm bên kia mèo không đổi hướng.

**9. Vì sao đọc điều khiển trong `Update` mà đặt vận tốc trong `FixedUpdate`?**
`Update` chạy mỗi khung hình nên không bỏ lỡ lần chạm nào. Vật lý chạy theo nhịp đều của `FixedUpdate`, nên đổi vận tốc ở đó thì chuyển động không phụ thuộc FPS.

**10. Mèo nảy cao bao nhiêu, tính thế nào?**
`Bounce` đặt vận tốc dọc bằng 14. Trọng lực là 9,81 × 3 = 29,43. Độ cao h = v² / 2g = 3,33 m, thời gian một cú nảy t = 2v / g = 0,95 giây.

**11. Vì sao đặt thẳng vận tốc mà không cộng lực?**
Để cú nảy nào cũng cao như nhau, dù trước đó mèo rơi nhanh hay chậm. Nếu cộng lực thì tốc độ rơi sẽ làm cú nảy cao thấp thất thường.

**12. Vì sao mèo đi xuyên được bệ từ dưới lên?**
Bệ có `PlatformEffector2D` một chiều (`useOneWay`, `surfaceArc` 160°) nên chỉ chặn từ phía trên. `Platform.TryBounce` còn kiểm tra mèo đang rơi và chân mèo ở trên mặt bệ thì mới cho nảy.

**13. Trúng đòn thì bị đẩy lùi thế nào? Sao không bị điều khiển ghi đè?**
`PlayerHealth.TakeDamage` tính hướng ngược phía kẻ địch rồi gọi `PlayerController.ApplyKnockback`, dùng `AddForce` kiểu `Impulse`. Trong 0,25 giây sau đó `FixedUpdate` không ghi vận tốc ngang, để cú đẩy diễn ra hết.

**14. Bất tử sau khi trúng đòn làm thế nào?**
`PlayerHealth` có một bộ đếm lùi, bình thường 1 giây, thẻ Long Shield cộng thêm 0,5 giây mỗi cấp. Còn bất tử thì `TakeDamage` thoát ngay. `PlayerController.UpdateBlink` cho mèo nhấp nháy trong lúc đó.

**15. Khi nào mèo chết?**
Khi hết tim, hoặc khi rơi thấp hơn mép dưới màn hình 1 m (`PlayerController.Update` gọi `PlayerHealth.Kill`). `Kill` chỉ tính lần gọi đầu tiên nên không bị Game Over hai lần.

**16. Mèo chạy tới mép màn hình thì sao?**
`ClampInsideScreen` giữ mèo lại ở mép, không cho vòng sang bên kia. Mép tính từ kích thước camera nên đúng trên mọi cỡ iPhone.

### 3.3 Bệ, camera, trà sữa, nền

**17. Bệ sinh vô tận thế nào?**
`PlatformSpawner.Update` sinh thêm bệ khi bệ cao nhất chưa vượt mép trên màn hình 4 m, và cất bệ đã rơi dưới mép dưới 2 m. Lúc nào cũng chỉ có khoảng một màn hình bệ.

**18. Object pool là gì, vì sao dùng?**
Là kho object dùng lại. Bệ khỏi màn hình thì tắt đi và cất vào `ObjectPool`, cần bệ mới thì lấy ra bật lên. Tránh tạo và hủy liên tục, vì việc đó tạo rác bộ nhớ và làm game khựng khi dọn rác. Trà sữa và kẻ địch cũng dùng pool.

**19. Game khó dần thế nào?**
`Difficulty` chạy từ 0 tới 1 khi bệ sinh ra ở độ cao từ 0 tới 300 m. Theo đó khoảng cách dọc lớn nhất tăng từ 2,3 lên 3,0 m, bệ hẹp lại, tỉ lệ bệ di chuyển tăng tới 35% và bệ hộp tới 25%.

**20. Sinh ngẫu nhiên thì làm sao chắc chắn nhảy tới được?**
`HorizontalReach` tính thời gian mèo bay lên rồi rơi xuống đúng độ cao của bệ mới, nhân với tốc độ ngang 7 và nhân 0,85 để chừa sai số. `PickX` chỉ đặt bệ trong tầm đó. Khoảng cách dọc không bao giờ quá 3,0 m, thấp hơn độ cao nảy 3,33 m.

**21. Bệ hộp vỡ rồi thì có bị kẹt không?**
Không. Không bao giờ có hai bệ hộp liền nhau, và bệ phía trên bệ hộp luôn được tính tầm với từ bệ chắc gần nhất bên dưới (`lastSolidX`, `lastSolidY`).

**22. Camera đi theo mèo thế nào?**
`CameraFollow.LateUpdate` chỉ đi lên, không đi xuống, nên rơi khỏi màn hình là thua. Làm mượt bằng `1 - Exp(-smooth * deltaTime)` để cảm giác giống nhau ở 30 hay 60 FPS. Dùng `LateUpdate` để camera chạy sau khi mèo đã di chuyển.

**23. Thẻ Boba Magnet hút trà sữa thế nào?**
`Collectible.UpdateMagnet` đo khoảng cách tới mèo. Vào trong bán kính thì ly tách khỏi bệ và bay về phía mèo bằng `MoveTowards`, 12 m mỗi giây.

**24. Nền đổi theo độ cao thế nào?**
`ZoneBackground` có hai lớp nền. Trong 20 m trước mỗi mốc 100, 250, 500 m, lớp mới hiện dần đè lên lớp cũ. Mỗi ảnh nền cao hơn màn hình 25% và trôi xuống chậm khi mèo lên cao. Bệ thường cũng đổi hình theo vùng (`GameArt.Platform`).

**25. Lỗi "bệ rộng gấp đôi" là gì?**
Bệ vừa tạo rộng gấp đôi thiết kế, bệ lấy lại từ pool thì đúng. Nguyên nhân: khi `drawMode` của `SpriteRenderer` rời kiểu `Simple`, Unity tự đổi `localScale`. Sửa bằng cách đặt `localScale` ở cuối hàm `Platform.Setup`. Bot đo bề rộng mọi bệ để lỗi không quay lại.

### 3.4 Kẻ địch

**26. Vì sao có lớp cha `EnemyBase`?**
Chó và chim khác nhau ở cách di chuyển, còn luật va chạm, bẹp xuống và trả về pool thì giống nhau. Phần chung viết một lần trong `EnemyBase`, mỗi con chỉ viết phần di chuyển trong `FixedUpdate`.

**27. Làm sao biết là dẫm hay trúng đòn?**
`EnemyBase.HandlePlayerContact`: mèo đang rơi **và** tâm mèo cao hơn tâm địch hơn 0,2 m thì là dẫm, mèo nảy mạnh gấp 1,2 lần. Mọi trường hợp khác là mất 1 tim.

**28. Chó tuần tra trên bệ đang di chuyển thì sao?**
Chó lưu vị trí so với tâm bệ (`localX`), nên bệ đi đâu chó theo đó. Tới cách mép 0,3 m thì quay đầu.

**29. Chim đuổi hoạt động thế nào? Vì sao có hai ngưỡng?**
`ChaserEnemy.UpdateState` có hai trạng thái: `Idle` và `Chase`. Mèo cách dưới 6 m thì đuổi, xa hơn 7,5 m mới thôi. Nếu dùng một ngưỡng, chim sẽ bật tắt liên tục khi mèo ở ngay ranh giới.

**30. Kẻ địch xuất hiện theo luật nào?**
`EnemySpawner.HandlePlatformSpawned` nghe mỗi lần có bệ mới. Từ độ cao 15 m, hai con cách nhau ít nhất 4 m theo chiều dọc. Tỉ lệ tăng dần tới 300 m, chó tối đa 30%, chim tối đa 15%. Không có chó trên bệ hộp.

### 3.5 Thẻ nâng cấp, điểm, giao diện

**31. Ba thẻ được rút thế nào?**
`Upgrades.RollChoices` gom các thẻ chưa đầy cấp, xáo trộn bằng Fisher–Yates rồi lấy ba thẻ đầu. Vì xáo một danh sách nên ba thẻ luôn khác nhau.

**32. Game dừng lại lúc chọn thẻ bằng cách nào?**
`UIManager` đặt `Time.timeScale = 0`, chọn xong đặt lại 1. Hiệu ứng thẻ bật ra vẫn chạy vì dùng `Time.unscaledDeltaTime`.

**33. Thẻ tác dụng vào game thế nào?**
Có hai cách. Tác dụng lâu dài thì nơi cần tự đọc số mới, ví dụ `Bounce` nhân với `Upgrades.JumpMultiplier`. Tác dụng tức thì thì nghe sự kiện `Upgrades.Picked`, ví dụ Jetpack và Extra Heart.

**34. Điểm tính thế nào, kỷ lục lưu ở đâu?**
Điểm = độ cao lớn nhất (làm tròn xuống) × 10 + 50 cho mỗi ly trà sữa, có Double Boba thì 100. Kỷ lục lưu trong `PlayerPrefs` khóa `best_score`, chỉ ghi khi Game Over và phá kỷ lục.

**35. Giao diện tự vừa mọi cỡ máy thế nào?**
`CanvasScaler` lấy chuẩn 1080 × 1920 rồi co giãn theo màn hình. `SafeAreaFitter` đẩy tim, điểm và số ly ra khỏi phần tai thỏ. Menu, thẻ và Game Over đặt theo tọa độ của màn hình 390 × 844, `PhoneStage` phóng to hoặc thu nhỏ cả khung cho vừa máy.

### 3.6 Âm thanh, hiệu ứng, Firebase

**36. Âm thanh được phát thế nào?**
`AudioManager` nghe `GameEvents`, không ai gọi thẳng nó. Có hai `AudioSource`: một cho tiếng ngắn (`PlayOneShot`, nhiều tiếng chồng nhau được), một cho nhạc nền lặp lại.

**37. Thiếu file âm thanh thì game có lỗi không?**
Không. `AudioManager.LoadClip` không thấy file thì dùng tiếng tự tạo bằng code trong `ProceduralAudio`. Riêng tiếng chọn thẻ không có bản dự phòng, thiếu file thì im lặng.

**38. Hạt bụi, sao, lửa làm thế nào?**
`GameFx` tạo sáu `ParticleSystem` bằng code và chỉ phun khi có sự kiện, ví dụ `OnStomp` phun sao và gọi rung màn hình.

**39. Firebase gửi gì, lúc nào?**
Ba sự kiện: `game_start`, `game_over` (điểm, độ cao, số ly, số giây, số thẻ) và `upgrade_picked` (tên thẻ, cấp). Crashlytics gửi báo cáo khi game crash. Chỉ chạy trên iPhone, trong Unity và bản Mac thì tắt.

### 3.7 Kiểm thử và hiệu năng

**40. Nhóm kiểm thử thế nào ngoài chơi tay?**
Bot `AutoPilot` tự chơi, tự chọn thẻ, tự chơi lại, rồi ghi ra số lỗi, FPS, bộ nhớ, bề rộng bệ và kết quả thử hai ngón tay. Trên Mac chạy bằng tham số `-autoplay` (xem mục "Test bot" trong [README](../README.md#test-bot-mac)), trên iPhone truyền qua biến môi trường `MEOSHIP_ARGS` (xem [PLAYTEST2.md](PLAYTEST2.md)).

**41. Game chạy bao nhiêu FPS?**
Trên máy Mac, bản release, bot chơi 62 giây: trung bình 59,8 FPS, 2 trên 3.391 khung chậm hơn 30 FPS, bộ nhớ 142 → 165 MB. Trên iPhone 13: trung bình 59,7 FPS, 5 trên 3.400 khung chậm hơn 30 FPS, khung lâu nhất 84 ms, bộ nhớ 77 → 103 MB, 0 lỗi. Bảng đầy đủ ở [PLAYTEST2.md](PLAYTEST2.md).

**42. Vì sao phải đặt `Application.targetFrameRate = 60`?**
Unity mặc định cho điện thoại chạy 30 FPS. Không đặt thì game trên iPhone chỉ được 30.

### 3.8 Quảng cáo và kiếm tiền

Đây là kịch bản giả định để nêu ý tưởng, nhóm không chi tiền thật. Bảng số liệu, công thức và nguồn: [BUSINESS.md](BUSINESS.md).

**43. Không có tiền quảng cáo thì nhóm làm ở nước nào?**
Việt Nam, bắt đầu từ trường mình. Nhóm sẽ tổ chức thi điểm, đăng TikTok và nhóm Zalo, cho chơi trên iPhone của nhóm. Không có tiền thì phải tới chỗ mình gặp được người chơi và nói cùng ngôn ngữ.

**44. Có khoảng 100$ thì chạy ở nước nào? Sao không phải Việt Nam?**
Philippines. Giá một lượt cài trên iPhone ở đó khoảng 0,32–0,79$, trang tiếng Anh dùng được ngay. Việt Nam rẻ hơn, nhưng luật không cho quảng cáo game khi chưa có giấy xác nhận phát hành, mà giấy này chỉ cấp cho doanh nghiệp.

**45. 100$ được bao nhiêu người cài, tính thế nào?**
Lấy 100 chia cho giá một lượt cài. Giá cao 0,79$ thì được 127 lượt, giá thấp 0,32$ thì được 312 lượt. Giá này của AppsFlyer, quý 3 năm 2026. Nhóm mới chạy lần đầu có thể phải trả đắt hơn.

**46. Bây giờ chạy quảng cáo luôn được không?**
Chưa. Game phải có trên App Store thì người xem quảng cáo mới có chỗ cài. Việc đó cần tài khoản Apple Developer, 99$ một năm, tính riêng ngoài 100$ tiền quảng cáo. Nhóm chỉ chuẩn bị gói TestFlight, nên phần này là kịch bản giả định để nêu ý tưởng. Giá quảng cáo trong đó vẫn là số thật, có nguồn.

**47. Game kiếm tiền bằng cách nào?**
Bốn cách: xem video để chơi tiếp hoặc nhân đôi số ly, quảng cáo toàn màn hình có giới hạn giữa các lượt, trả một lần 1,99$ để bỏ quảng cáo, và trang phục cho mèo. Không bao giờ chen vào lúc mèo đang nhảy hoặc đang chọn thẻ. Bản hiện tại chưa có phần nào trong số này.

**48. 100$ đó có lấy lại được không?**
Không. Theo mô hình của nhóm, 1.000 lượt cài thu khoảng 12$, còn mua 1.000 lượt cài ở Philippines tốn 320–790$. Nên 100$ là để đo xem người chơi có quay lại không. Số lượt cài mỗi tháng và tỉ lệ mua là giả định; giá quảng cáo và tỉ lệ quay lại có nguồn.

### 3.9 Bảng xếp hạng online

**49. Bảng xếp hạng hoạt động thế nào?**
Khi về Menu và khi Game Over, `ScoreManager` báo kỷ lục cho `LeaderboardService`. Máy chủ chưa có điểm đó thì `FirestoreBackend` gửi lên Cloud Firestore, mỗi người chơi một dòng gồm biệt danh và điểm. Lúc mở bảng, game tải 10 dòng cao nhất và hỏi máy chủ có bao nhiêu người cao điểm hơn mình. Hạng = số đó + 1.

**50. Không có mạng thì sao?**
Game chơi như thường, vì trong lượt chơi không bắt đầu yêu cầu mạng nào. Điện thoại nhớ điểm mà máy chủ đã có (`sentScore`). Kỷ lục cao hơn số đó nghĩa là còn điểm chưa gửi, và lần về Menu, Game Over hoặc mở bảng sau đó sẽ gửi lại. Chỉ cần nhớ một số, vì chỉ điểm cao nhất có ý nghĩa. Bảng vẫn hiện danh sách tải lần cuối, có ghép sẵn điểm mới của mình (`Ranking`).

**51. Repo công khai, người lạ gửi điểm giả thì sao?**
Không tin code trong game, vì người lạ có thể gọi thẳng máy chủ. Luật nằm trên máy chủ (`firebase/firestore.rules`): mỗi tài khoản chỉ ghi được dòng của mình, điểm chỉ tăng, là số nguyên từ 1 đến 100.000, biệt danh 1–12 ký tự, không ai xóa được. Luật không biết điểm có phải chơi thật hay không, nên vẫn có thể có điểm bịa trong giới hạn. Muốn chặn hẳn phải có máy chủ chấm lại cả lượt chơi. Nhóm xóa được dòng sai trong Firebase Console.

**52. Vì sao gọi REST mà không dùng Firestore SDK hay Game Center?**
SDK thêm nhiều thư viện native (gRPC, abseil, LevelDB) vào app, trong khi game chỉ cần gửi một dòng và tải mười dòng. `UnityWebRequest` có sẵn trong Unity, và chạy giống nhau trên iPhone, Mac và trong Unity nên bot kiểm thử được. Đổi lại nhóm phải tự viết phần chờ gửi khi mất mạng. Game Center phải cài trong App Store Connect, cần tài khoản Apple Developer trả phí.

**53. Người chơi có phải đăng nhập không? Game gửi những gì?**
Không phải đăng nhập. Lần đầu liên lạc với máy chủ, game tự tạo một tài khoản ẩn danh của Firebase, tức là một mã ngẫu nhiên. Game chỉ gửi biệt danh và điểm, không gửi tên thật, email hay mã máy. Xóa app rồi cài lại thì thành người chơi mới, dòng cũ vẫn còn trên bảng.

## 4. Câu hỏi khó

**Thẻ Super Jump ghi "Bounce 10% higher", vậy có cao hơn đúng 10% không?**
Không. Thẻ tăng *vận tốc* 10%. Độ cao tỉ lệ với bình phương vận tốc nên tăng 1,1² = 1,21, tức là cao hơn 21%. Cấp 3 tăng 30% vận tốc, cao hơn 69%.

**Mèo rơi rất nhanh có xuyên qua bệ không?**
`Rigidbody2D` của mèo để `Collision Detection` là `Continuous`, nên Unity kiểm tra cả đoạn đường giữa hai bước vật lý.

**`GameManager` là singleton, có gì không tốt?**
Tiện vì nơi nào cũng gọi được `GameManager.Instance`, nhưng làm các lớp phụ thuộc vào nó và khó thử riêng. Nhóm chỉ dùng một singleton này trong scene, các phần còn lại nói chuyện qua `GameEvents`.

**Chơi lại nhiều lần có bị rò bộ nhớ không?**
Bot ghi bộ nhớ, số texture và số material ở đầu mỗi lượt (dòng `MEMORY`). Các số tăng ở lượt đầu vì game nạp thêm hình, rồi đứng yên. Lần đo 4 lượt trên Mac: 143, 165, 165, 165 MB; texture 50, 53, 55, 55; material 13, 30, 30, 30.

**Vì sao không dùng `Animator`?**
Mèo chỉ có bốn hình tĩnh: đứng, nhảy, bay, trúng đòn. `PlayerSkin.LateUpdate` chọn hình bằng vài câu `if`, đơn giản hơn một sơ đồ animation. Cảm giác chuyển động đến từ co giãn khi nảy (`UpdateSquash`).

**Muốn thêm một kẻ địch thứ ba thì làm gì?**
Viết lớp kế thừa `EnemyBase` với cách di chuyển riêng, tạo prefab, thêm một pool và một khoảng tỉ lệ trong `EnemySpawner`. Luật dẫm, âm thanh và hiệu ứng có sẵn, không phải sửa.

**Vì sao chưa có nút tạm dừng?**
Nhóm ưu tiên vòng chơi chính, một lượt chỉ 1–2 phút. Cách làm đã có sẵn: `Time.timeScale = 0` như lúc chọn thẻ, cộng một bảng giao diện.

**Phần nào nhóm tự làm, phần nào dùng của người khác?**
Trả lời đúng sự thật. Dùng của người khác: Unity, Firebase SDK, âm thanh CC0, font Phudu và Be Vietnam Pro (nguồn ghi trong [CREDITS.md](CREDITS.md)). Công cụ hỗ trợ khi làm bài: [nhóm ghi đúng thực tế].

## 5. Nếu thầy yêu cầu sửa thử tại chỗ

Đa số con số được lưu trong scene hoặc prefab. **Sửa số mặc định trong file `.cs` sẽ không có tác dụng**, phải sửa trong Inspector của Unity.

| Yêu cầu | Sửa ở đâu | Cần nhớ |
|---|---|---|
| Mèo nảy cao hơn | `Player` → `PlayerController` → Jump Velocity | Sửa cả Player Jump Velocity trong `PlatformSpawner`, nếu không tầm với tính sai |
| Mèo chạy nhanh hơn | `Player` → `PlayerController` → Move Speed | Sửa cả Player Move Speed trong `PlatformSpawner` |
| Mèo rơi chậm hơn | `Player` → `Rigidbody2D` → Gravity Scale | Trọng lực nhỏ hơn thì mèo cũng nảy cao hơn. Sửa Player Gravity trong `PlatformSpawner` = 9,81 × số mới |
| Bất tử lâu hơn | `Player` → `PlayerHealth` → Invincible Time | |
| Nhiều trà sữa hơn | `PlatformSpawner` → Collectible Chance | 0 đến 1 |
| Khó nhanh hơn | `PlatformSpawner` → Difficulty Height và `EnemySpawner` → Max Difficulty Height | Số nhỏ hơn là khó sớm hơn |
| Chó đi nhanh hơn | Prefab `Dog` → `PatrolEnemy` → Speed | |
| Chim đuổi từ xa hơn | Prefab `Bird` → `ChaserEnemy` → Detect Range | |
| Nhạc nhỏ hơn | `Managers` → `AudioManager` → Music Volume | |
| Chọn thẻ thường xuyên hơn | `Upgrades.PickEveryHeight` trong code | Đây là hằng số trong code, sửa file `.cs` |
| Trà sữa nhiều điểm hơn | `PointsPerBoba` trong `ScoreManager.cs` | Hằng số trong code |

Mở sẵn Unity với scene `Main` trước khi vào phòng, và thử mỗi dòng trong bảng ít nhất một lần.
