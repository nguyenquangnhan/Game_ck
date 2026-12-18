# Banana Cat — Hành Trình Giải Cứu Apple Cat

Game 2D Action Platformer phong cách Meme Pixel được xây dựng bằng **Unity 6 (URP 2D)** kết hợp **New Input System** và **hệ thống AI hành vi cho kẻ thù & Boss**.

---

## 1. Cốt truyện & Tổng quan
Người chơi vào vai **Banana Cat**, băng qua 4 vùng đất đầy thử thách để tiến vào **Lâu Đài Meme**, đánh bại **Boss Pop Cat** và giải cứu **Apple Cat** đang bị giam giữ.

### Luồng màn hình
```text
Introduction (Menu chính)
   ├── Hướng dẫn / Nhân vật / Bảng xếp hạng
   └── Chơi ngay ─▶ Level 1 ─▶ Level 2 ─▶ Level 3 ─▶ Level 4 (Boss)
                                                           ├── Hạ Boss & chạm Apple Cat ─▶ CHIẾN THẮNG (Victory)
                                                           └── Mất hết 3 Trái Tim ──────▶ GameOver ("WASTED")
```

---

## 2. Công nghệ sử dụng
- **Engine:** Unity 6 (`6000.5.9f1`)
- **Render Pipeline:** Universal Render Pipeline 2D (URP 2D), 2D Lighting (`Light2D`) & Post-Processing Bloom (`Global Volume`)
- **Input:** Unity **New Input System** (`com.unity.inputsystem`, `activeInputHandler: 1`) & `InputSystemUIInputModule`
- **UI & Typography:** TextMeshPro Dynamic SDF hỗ trợ đầy đủ tiếng Việt có dấu (`CandaraBold_SDF`, `CalibriRegular_SDF`), Canvas Scaler chế độ `Expand`
- **Tilemap & Level Design:** CompositeCollider2D & 4 bộ Tile Palette riêng biệt cho từng màn (tổng 550 tiles)

---

## 3. Điều khiển & Cơ chế nhân vật chính — Banana Cat

| Phím điều khiển | Chức năng |
| :--- | :--- |
| `A` / `D` hoặc `←` / `→` | Di chuyển trái / phải |
| `Space` hoặc `W` / `↑` | Nhảy & **Nhảy đúp (Double Jump)** *(hỗ trợ Coyote Time, Jump Buffer, Variable Jump)* |
| `W` / `S` hoặc `↑` / `↓` | Leo thang lên / xuống hầm ngầm *(Level 1)* |
| **`J`** | **Khóc Ròng (Cry Puddle):** Tiêu tốn Thanh Nước Mắt để tạo vũng nước tại chỗ dùng `PhysicsMaterial2D` độ ma sát `0`, khiến kẻ thù (đặc biệt là Chó Cheems) trượt đà mất kiểm soát |
| **`K`** | **Khiên Bảo Vệ (Shield):** Tạo vòng sáng chặn mọi đòn tấn công & đạn trong **2 giây** *(thời gian hồi chiêu 5 giây)* |

---

## 4. Hệ thống Kẻ thù, Boss & Ứng dụng AI

| Nhân vật | Màn xuất hiện | Vai trò & Cơ chế | Thuật toán AI ứng dụng |
| :--- | :--- | :--- | :--- |
| **Mèo Maxwell** | Level 1 | Tuần tra tịnh tiến và xoay 3D liên tục (19 frame), đóng vai trò bẫy gai di động. | Tuần tra biên độ cố định (`MaxwellHazard.cs`). |
| **Ếch Pepe** | Level 2, 3 | Pháo đài tầm xa đứng trên các bục cao, bắn đạn nước mắt theo quỹ đạo parabol. Đạp lên đầu để tiêu diệt (`+50` điểm) hoặc bật Khiên `K` chặn đạn. | **Predictive Ballistic Aiming (Bắn đón đầu parabol):** Đọc vận tốc thực của Banana Cat, ước lượng thời gian bay và giải phương trình động học 2D để đón đầu mục tiêu (`PepeTurret.cs`). |
| **Chó Cheems** | Level 3 | Kẻ rượt đuổi tốc độ cao. Bị khắc chế mạnh nhất bởi vũng nước **Khóc Ròng (`J`)** để gài trượt đà rớt xuống hố gai (`+50` điểm). | **Finite State Machine (FSM 5 trạng thái) + Raycast Line-of-Sight:** `Patrol` → `Alert` → `Chase` → `Search` → `Slip`. Dùng `Physics2D.Linecast` kiểm tra tầm nhìn không xuyên tường (`CheemsChaser.cs`). |
| **Boss Pop Cat** | Level 4 | Đầu mèo khổng lồ án ngữ lồng giam Apple Cat, 3 HP, há miệng phát nhịp *"Pop"* phun cầu lửa. Kích hoạt 2 công tắc tường để thả tạ sắt (`Rigidbody2D`) rơi trúng đầu Boss. | **Adaptive 3-Phase & Shield-Bait AI (Decision Tree):** Đổi chiến thuật theo lượng máu (*Phase 1: Aimed Double Pop* → *Phase 2: Fan Spread 3 tia* → *Phase 3 Enrage: Quạt 3 tia + Mưa Cầu Lửa từ trần*) và chủ động bắn nhử nhịp lệch khi phát hiện người chơi bật Khiên `K` (`PopCatBoss.cs`). |
| **Apple Cat** | Level 4 | Nhân vật bị giam trong lồng sắt phía sau Boss Pop Cat. Sau khi hạ Boss, lồng mở ra — Banana Cat chạy tới **chạm vào Apple Cat** để giải cứu (`+100` điểm) và kích hoạt **Màn hình Chiến Thắng**. | Trạng thái chờ giải cứu & kích hoạt Victory (`AppleCatRescue.cs`). |

> **Mẹo demo AI trong Unity Editor:** Khi đang ở chế độ Play, bật nút **Gizmos** ở góc trên phải **Scene View** và chọn `Cheems` (xem vùng tầm nhìn đổi màu Xanh / Vàng / Đỏ & tia khóa mục tiêu) hoặc `Pepe` (xem đường cong parabol dự đoán màu xanh cyan).

---

## 5. Cấu trúc 4 Level & 6 Scene

1. **`Introduction.unity`** — Màn hình mở đầu dùng ảnh nền ghép 4 thế giới, gồm các nút **Chơi Ngay**, **Hướng Dẫn**, **Nhân Vật**, **Bảng Xếp Hạng**, **Thoát Game**.
2. **`level 1.unity` — Bãi Biển Khởi Đầu (Tutorial):**
   - Địa hình đảo biển phẳng, hang nông và hầm ngầm bonus có thang leo.
   - Gồm 13 Mảnh Chuối, 3 Mèo Maxwell, 1 Checkpoint và Cờ đích (`GoalFlag`).
3. **`level 2.unity` — Thành Phố Pixel (Thử thách Không gian):**
   - Thành phố Sci-Fi về đêm nhiều tầng, bệ nhô, sàn di chuyển ngang/dọc, gai kim loại và 2 tia laser đỏ.
   - Gồm 10 Mảnh Chuối, 3 Ếch Pepe trên cao, **2 Công tắc tắt laser (`LaserSwitch_1`, `LaserSwitch_2`)**, 1 Checkpoint và Cờ đích.
4. **`level 3.unity` — Khu Rừng Hỗn Loạn (Thử thách Tốc độ):**
   - Hang rêu & rừng phát sáng nhiều dốc, hố gai và sàn di chuyển.
   - Gồm 10 Mảnh Chuối, 3 Chó Cheems rượt đuổi kết hợp 2 Ếch Pepe bắn tỉa, 1 Checkpoint và Cờ đích.
5. **`level 4.unity` — Lâu Đài Meme (Trận Chiến Cuối Cùng):**
   - Lâu đài Gothic có cầu gỗ, hồ axit và đại sảnh đấu trường Boss.
   - Gồm **2 Checkpoint** (1 ngay cửa đấu trường + 1 chọn **ngẫu nhiên 1 trong 3 góc** mỗi lần vào màn), **Boss Pop Cat (3 HP)** có thanh máu riêng trên HUD, **2 Công tắc tường thả tạ sắt**, **Lồng giam Apple Cat** và **Màn hình Chiến Thắng (Victory)**.
6. **`GameOver.unity`** — Màn hình tối **"WASTED"** khi mất toàn bộ 3 Trái Tim, gồm nút **Chơi Lại** và **Về Menu**.

---

## 6. Luật chơi & Hệ thống điểm số
- **Điểm số (Score):**
  - Nhặt **Mảnh Chuối**: `+10` điểm *(đồng thời hồi Thanh Nước Mắt)*.
  - Tiêu diệt kẻ thù (đạp đầu Pepe, gài Cheems rớt vực/hố gai, thả tạ trúng Boss): `+50` điểm.
  - Giải cứu Apple Cat ở Level 4: `+100` điểm.
  - **Chống cắm trại (Anti-camp):** Đứng yên liên tục quá **10 giây** bị trừ `-5` điểm.
- **Điều kiện qua màn:**
  - **Level 1, 2, 3:** Phải **ăn hết toàn bộ Mảnh Chuối trong màn** thì Cờ đích (`GoalFlag`) mới mở khóa cho qua màn tiếp theo.
  - **Level 4:** Đánh bại **Boss Pop Cat** để mở lồng giam, sau đó **chạm vào Apple Cat** để chiến thắng.
- **Sinh mệnh (HP) & Checkpoint:**
  - Người chơi có tối đa **3 Trái Tim** (giữ xuyên suốt 4 màn qua `GameManager`).
  - Trúng đòn/đạn/gai: mất **1 Tim**, bật **vô địch nhấp nháy (I-frame) 1.5 giây** và **đẩy lùi (Knockback)**.
  - Rơi vào **Death Zone** (vực sâu / hồ axit): mất **1 Tim** và hồi sinh tại **Checkpoint** gần nhất. Hết 3 Tim → chuyển `GameOver`.

---

## 7. Cấu trúc thư mục mã nguồn (`Assets/Scripts/`)

```text
Assets/Scripts/
├── Core/
│   ├── GameManager.cs              # Quản lý Điểm, 3 Tim, Checkpoint, chuyển GameOver (DontDestroyOnLoad)
│   ├── CameraFollow2D.cs           # Camera bám theo Player mượt trong biên map
│   ├── Checkpoint.cs               # Điểm hồi sinh (hỗ trợ vị trí cố định & góc ngẫu nhiên)
│   └── LevelGoal.cs                # Cờ đích kiểm tra điều kiện ăn hết chuối để qua màn
├── Player/
│   ├── PlayerController.cs         # Di chuyển, Nhảy đúp, Coyote Time, Jump Buffer (New Input System)
│   ├── PlayerSkillsAndHealth.cs    # Khóc Ròng (J), Khiên (K), HP, I-frame, Knockback, Anti-camp
│   ├── CryPuddle.cs                # Vũng nước ma sát 0 làm trượt ngã Cheems
│   └── PlayerDustEffect.cs         # Hiệu ứng bụi chân khi chạy và tiếp đất
├── Enemies/
│   ├── MaxwellHazard.cs            # Mèo Maxwell tuần tra & animation xoay 3D 19 frame
│   ├── PepeTurret.cs               # Ếch Pepe + AI bắn đón đầu parabol (Predictive Ballistic)
│   ├── CheemsChaser.cs             # Chó Cheems + FSM 5 trạng thái & Raycast tầm nhìn
│   ├── PopCatBoss.cs               # Boss Pop Cat + Adaptive 3-Phase & Shield-Bait AI
│   └── ProjectileHazard.cs         # Đạn nước mắt của Pepe và cầu lửa của Boss
├── World/
│   ├── BananaCollectible.cs        # Mảnh Chuối (+10đ, hồi nước mắt, đếm tiến độ trong màn)
│   ├── AppleCatRescue.cs           # Giải cứu Apple Cat kích hoạt màn hình Chiến Thắng
│   ├── WallSwitchWeight.cs         # Công tắc tường thả tạ sắt Rigidbody2D (Level 4)
│   ├── LaserSwitch.cs              # Công tắc tắt tia laser đỏ (Level 2)
│   ├── MovingPlatform.cs           # Sàn di chuyển ngang/dọc
│   ├── LadderClimb.cs              # Leo thang hầm ngầm (Level 1)
│   ├── SpikeHazard.cs              # Gai/laser gây sát thương & tiêu diệt Cheems (+50đ)
│   └── DeathZone.cs                # Vực thẳm & hồ axit hồi sinh tại Checkpoint
└── UI/
    ├── IntroMenuController.cs      # Menu mở đầu & các bảng Hướng dẫn / Nhân vật / Xếp hạng
    ├── GameHUD.cs                  # HUD hiển thị Tim, Điểm, Chuối, Nước Mắt, Khiên & thông báo
    └── GameOverController.cs       # Xử lý nút Chơi lại & Về Menu cho GameOver / Victory
```

### Tile Palettes (`Assets/TilePalettes/`)
- `Level1_Beach_Palette.prefab` (157 tiles)
- `Level2_SciFiCity_Palette.prefab` (81 tiles)
- `Level3_MossyCavern_Palette.prefab` (116 tiles)
- `Level4_BossCastle_Palette.prefab` (196 tiles)

---

## 8. Hướng dẫn cài đặt & chạy dự án
1. Cài đặt **Unity Hub** và **Unity Editor 6 (`6000.5.9f1`)** (hoặc bản Unity 6 tương thích).
2. Clone repository:
   ```bash
   git clone https://github.com/nguyenquangnhan/Game_ck.git
   ```
3. Mở dự án trong Unity Hub (`Open` → chọn thư mục vừa clone).
4. Mở scene `Assets/Scenes/Introduction.unity` và nhấn **Play** để trải nghiệm trọn vẹn từ đầu đến cuối.
