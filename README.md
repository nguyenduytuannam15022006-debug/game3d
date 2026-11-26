# Nông Trại Nắng Mai

Một game nông trại nhỏ, vui tươi lấy cảm hứng từ Hay Day. Toàn bộ hình ảnh và âm thanh được vẽ/tổng hợp bằng mã C# — không dùng asset trả phí.

![Nông trại Nắng Mai](Docs/screenshot.png)

## Chơi ngay

Bản WebGL đã được build sẵn trong thư mục `BuildWebGL`.

1. Cài [Node.js](https://nodejs.org/) (nếu chưa có).
2. Nhấp đúp **`ChoiGame.bat`**.
3. Trình duyệt mở `http://127.0.0.1:8000/`.

Hoặc chạy thủ công:

```bat
node Tools\serve.js BuildWebGL 8000
```

> Không mở trực tiếp `index.html` bằng `file://` — WebGL cần một máy chủ HTTP.
> Có thể dùng bất kỳ static server nào, miễn là file `.wasm` được trả về đúng MIME type `application/wasm`.

Tiến trình được lưu tự động vào IndexedDB của trình duyệt (theo đúng địa chỉ web bạn truy cập), nên đóng tab rồi mở lại vẫn giữ nguyên nông trại.

## Cách chơi

- **Chọn hạt giống** ở thanh dưới màn hình, sau đó chạm vào ô đất trống để gieo.
- Khi cây chín, chạm lại vào ô đất để thu hoạch.
- Chạm **chuồng gà / chuồng bò** (hoặc con vật) để cho ăn và nhận trứng, sữa.
- Chạm **cối xay gió, lò bánh, xưởng sữa** để chế biến nông sản, dùng gem để tăng tốc.
- Chạm **xe tải / bảng đơn hàng** để xem đơn của khách và giao hàng lấy xu, XP.
- **Quầy bán hàng** cho phép bán nông sản và mua thêm ô đất.
- **Kho nông sản** hiển thị toàn bộ vật phẩm đang có.
- **Nhà nông trại** xem thành tích, thành tựu và hướng dẫn chơi.
- Hoàn thành nhiệm vụ theo hướng dẫn để lên cấp và mở khóa cây trồng, công thức mới.
- Nút âm thanh ở góc trên bên phải để bật/tắt tiếng, nút bánh răng để mở cài đặt.

Chuột hoặc chạm (điện thoại/tablet) đều dùng được; phím `Esc` để đóng cửa sổ.

## Tính năng

- Đảo nông trại isometric vẽ hoàn toàn bằng hình khối thủ tục.
- 6 loại cây trồng, 2 loại vật nuôi, 5 công thức chế biến.
- 9 ô đất có thể mở rộng, hệ thống cấp độ và mở khóa theo cấp.
- Đơn hàng của khách, kinh tế xu, XP, gem tăng tốc và bảng thành tích.
- Chuỗi nhiệm vụ hướng dẫn, popup chúc mừng, phần thưởng và lên cấp.
- Lưu/tải tự động, tổng kết khi quay lại sau thời gian dài vắng mặt.
- Giao diện tiếng Việt, font Be Vietnam Pro.
- Âm thanh môi trường và hiệu ứng âm thanh tổng hợp bằng mã.

| Màn hình chào mừng | Bảng đơn hàng |
|---|---|
| ![Chào mừng](Docs/welcome.png) | ![Đơn hàng](Docs/orders.png) |

## Mở bằng Unity

Yêu cầu: **Unity 6 (6000.6.7f1)** với **WebGL Build Support**.

1. Mở Unity Hub → **Add project from disk** → chọn `D:\kn nam3\game3d`.
2. Mở scene `Assets/Scenes/Main.unity`.
3. Nhấn **Play** để chơi trong Editor.
4. Build bản web: menu **Nông Trại → Build WebGL**.

Build bằng dòng lệnh:

```bat
"D:\Unity\Hub\Editor\6000.6.7f1\Editor\Unity.exe" -batchmode -nographics -quit ^
  -projectPath "D:\kn nam3\game3d" ^
  -executeMethod SunnyFarm.EditorTools.ProjectSetup.BuildWebGL ^
  -logFile build.log
```

Kết quả nằm trong `BuildWebGL/` (~53 MB).

> Dự án dùng template WebGL riêng (`Assets/WebGLTemplates/SunnyFarm`) bật
> `config.autoSyncPersistentDataPath = true` để dữ liệu lưu của người chơi
> được đồng bộ lên IndexedDB. Nếu template bị xóa, menu build sẽ tự tạo lại
> từ template mặc định của Unity.

## Cấu trúc chính

```
Assets/
  Scenes/Main.unity              Scene chính (chỉ chứa FarmGame)
  Scripts/
    Core/FarmGame.cs             Vòng lặp game, kinh tế, lưu trữ, nhiệm vụ
    Core/GameDefs.cs             Dữ liệu cây trồng, vật nuôi, công thức, đơn hàng
    Core/SaveData.cs             Mô hình bản lưu
    UI/UIFactory.cs              Bộ dựng UGUI và nạp font
    UI/Hud.cs                    HUD, thanh hạt giống, hiệu ứng nổi
    UI/Panels.cs                 Các cửa sổ: cửa hàng, kho, đơn hàng, v.v.
    World/WorldView.cs           Dựng đảo, công trình, điểm chạm
    Art/*.cs                     Vẽ sprite, icon, nhân vật bằng mã
    Audio/Sound.cs               Tổng hợp nhạc nền và hiệu ứng
    Editor/ProjectSetup.cs       Thiết lập dự án và build WebGL
  Resources/Fonts/               Be Vietnam Pro (OFL)
  WebGLTemplates/SunnyFarm/      Template WebGL riêng (bật tự lưu IndexedDB)
Tools/serve.js                   Máy chủ tĩnh để chơi bản WebGL
ChoiGame.bat                     Mở máy chủ và trình duyệt
Docs/                            Ảnh chụp màn hình
```

## Ghi công

- Font **Be Vietnam Pro** của Lâm Bảo — SIL Open Font License 1.1 (`Assets/Resources/Fonts/OFL.txt`).
- Toàn bộ đồ họa, biểu tượng và âm thanh còn lại được tạo thủ tục bằng mã trong dự án.

Chúc bạn có một mùa gặt thật vui! 🌾
