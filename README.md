# GUNNER2D

Game bắn súng 2D top-down được làm bằng Unity. Người chơi di chuyển, bắn, nạp đạn, dash để sinh tồn, thu thập **Energy** để gọi boss và nhặt **Item** để chiến thắng.

## Tính năng

- Bắn súng, nạp đạn, dash, overclock
- Hệ thống điểm số và kill streak
- Nhiều loại enemy khác nhau
- Boss 2 phase, tăng độ khó theo từng giai đoạn
- UI cho HP, ammo, score, combo, energy và menu
- Âm thanh + con trỏ thay đổi theo trạng thái

## Điều khiển

- `WASD` / phím mũi tên: di chuyển
- Chuột trái: bắn
- `R` / chuột phải: nạp đạn
- `Space` / `Left Shift`: dash
- `F`: overclock
- `Esc`: tạm dừng

## Cách chạy

1. Mở project bằng **Unity 6000.2.9f1**.
2. Mở scene `Assets/Scenes/Gunner2D.unity`.
3. Nhấn **Play**.

## Công nghệ

- Unity 6000.2.9f1
- URP 17.2.0
- Cinemachine
- TextMesh Pro
- Physics2D

## Cấu trúc chính

- `Assets/Scripts/` – logic gameplay
- `Assets/Scenes/` – scene chính và scene dự phòng
- `Assets/Prefabs/` – enemy, bullet, UI, hiệu ứng
- `Assets/Audio/` – nhạc nền và SFX
- `Assets/Cursor/` – sprite con trỏ
