# Kawaii Sitting

3.0.0 · Chưa phát hành

Chọn trong 26 tư thế cho VRChat. Bộ nữ và bộ nam đều có 3 tư thế ngồi ghế và 6 tư thế ngồi sàn. Hai bộ dùng chung 8 tư thế nằm hoặc cúi chào.

- [Trang sản phẩm BOOTH](https://yunisaki.booth.pm/items/3611536)
- [Lịch sử thay đổi](CHANGELOG.md)

## Cập nhật từ phiên bản cũ

1. Lưu cảnh hiện tại, sao lưu toàn bộ dự án Unity rồi làm việc trên bản sao.
2. Nếu trước đây bạn đã cài phiên bản cũ trực tiếp trên avatar, hãy tạm giữ nguyên thiết lập cũ. Giữ prefab tích hợp ở vị trí ban đầu.
3. Nếu bạn dùng Kawaii Posing, trước tiên hãy cập nhật lên phiên bản 3.2.1 trở lên qua ALCOM hoặc VCC.
4. Nhập trình cài đặt theo hướng dẫn bên dưới. Trong cửa sổ “Chuyển từ phiên bản cũ”, hãy kiểm tra tên sản phẩm. Nếu có dữ liệu avatar, hãy kiểm tra cả nơi dữ liệu sẽ được chuyển đến. Quá trình chuyển sẽ dừng nếu phát hiện tệp đã thêm hoặc chỉnh sửa.
5. Chỉ khi bạn đồng ý, trình cài đặt mới chuyển `UserGeneratedData`, nếu có, đến `Assets/UniSakiStudio/KawaiiSitting_UserGeneratedData` để bảo vệ dữ liệu. Sau đó, thư mục cũ `Assets/UniSakiStudio/KawaiiSitting` và tệp `KawaiiSitting.meta` được chuyển vào Thùng rác trước khi thêm phiên bản mới. Nếu bạn hủy, dữ liệu cũ sẽ được giữ nguyên.

Prefab tích hợp cũ và prefab mới dùng chung GUID nên các tham chiếu có thể tạm thời bị ngắt. Không lưu đè cảnh hoặc prefab cho đến khi cài đặt xong và các vị trí cùng tham chiếu ban đầu được khôi phục. Không thêm lại prefab đã có.

**Nếu đã cài trực tiếp phiên bản cũ**, hãy cài gói mới, nhấp chuột phải vào avatar trong Hierarchy rồi chọn “Unisaki Studio” → “Thêm Kawaii Sitting (Nữ)” hoặc “Thêm Kawaii Sitting (Nam)”. Kiểm tra các thiết lập được liệt kê trước bước “Tạo trước” và xác nhận gỡ bỏ. Nếu bạn hủy, công cụ sẽ không được thêm vào avatar.

Thao tác này áp dụng cho thiết lập lớp Base, menu và tham số của phiên bản cũ. Avatar được gán bản sao của các menu và tham số cần thiết. Các tệp gốc được giữ nguyên.

Nếu đã thêm công cụ mới, bạn có thể gỡ thiết lập cũ trong Inspector của avatar hoặc Kawaii Sitting. Nếu sản phẩm khác cũng dùng những thiết lập này, hãy làm theo hướng dẫn trên màn hình và không gỡ tất cả cùng lúc.

## Cách cài đặt

1. Giải nén tệp ZIP đã mua và nhập `可愛い座りツール.unitypackage` vào Unity. Làm theo hướng dẫn để thiết lập giấy phép và các gói.
2. Nhấp chuột phải vào avatar trong Hierarchy rồi chọn “Thêm Kawaii Sitting (Nữ)” hoặc “Thêm Kawaii Sitting (Nam)” trong “Unisaki Studio”. Xem trước các tư thế trong Inspector trước khi tải avatar lên.

Cập nhật đồng thời sản phẩm này và Unisaki Posing System trong ALCOM hoặc VCC.

Unisaki Posing System `^3.3.4`

Yêu cầu Unity 2022.3, VRChat Avatars SDK 3.10.4 trở lên, Modular Avatar dòng 1.x phiên bản 1.16.2 trở lên và NDMF dòng 1.x phiên bản 1.14.8 trở lên. Cập nhật các gói cần thiết cùng nhau qua VCC hoặc ALCOM.

## Điều khiển cơ bản trong trò chơi

Trong Expressions, chọn một tư thế cho từng vị trí (ngồi ghế, ngồi sàn và nằm). Thay đổi độ cao của đầu để đổi tư thế. Ghế không có thao tác Sit vẫn dùng được.

| Menu | Tư thế |
| --- | --- |
| [Ghế] Nữ | Ngồi bình thường · Vắt chéo chân · Quỳ thẳng |
| [Sàn] Nữ | Ngồi xếp bằng · Ngồi trên gót chân · Duỗi chân · Co gối · Co một gối · Ngồi chữ W |
| [Ghế] Nam | Ngồi bình thường · Vắt chéo chân · Quỳ thẳng |
| [Sàn] Nam | Ngồi xếp bằng · Ngồi trên gót chân · Duỗi chân · Co gối · Co một gối · Bắt chéo cổ chân |
| Tư thế ngủ | Phủ phục · Cúi chào khi quỳ · Nằm ngửa · Nằm vắt chéo chân · Nằm dang tay chân · Nằm sấp · Gối tay phải · Gối tay trái |

Bạn có thể bật/tắt khóa đầu, tay và chân để điều chỉnh phần cơ thể bám theo chuyển động của mình. Khi dùng “Khóa chân”, bạn có thể cử động đầu trong khi vẫn giữ tư thế phía chân. Nếu muốn lật đối xứng hoặc chỉnh độ cao của tư thế, hãy bật trước các tính năng tương ứng trong Unity.

## Vị trí thiết lập

| Thẻ | Thiết lập chính |
| --- | --- |
| Tính năng | Thêm menu trong trò chơi, chế độ chụp, thở, ảnh biểu tượng và kiểm tra mức dùng tham số |
| Tư thế | Tư thế sử dụng, tìm kiếm, thêm, sắp xếp, xem trước và hiệu chỉnh hoạt ảnh |
| Thiết lập avatar | Hiệu chỉnh cơ thể, nhập tư thế gốc và chuyển động tự tạo, thiết lập sẵn |

Hãy bật các tính năng cần thiết trước khi tải lên. Mục nào có “Mở thiết lập” thì có thể hiển thị thiết lập chi tiết ngay bên dưới.

## Ngôn ngữ hiển thị và tài liệu ngoại tuyến

Chọn ngôn ngữ hiển thị bằng “Language / 言語” ở đầu Inspector. Một lựa chọn áp dụng cho cả Inspector và menu VRChat được tạo. Tải avatar lên lại để thay đổi ngôn ngữ trong trò chơi.

Nếu chưa chọn, hệ thống dùng ngôn ngữ máy tính; ngôn ngữ không được hỗ trợ sẽ dùng tiếng Anh. Hỗ trợ Windows, macOS và Linux. Ngôn ngữ chọn gần nhất được lưu trong EditorPrefs và dùng cho các dự án khác của cùng người dùng hệ điều hành trên máy này. Tất cả công cụ tạo dáng và avatar dùng chung một ngôn ngữ. Thay đổi trong Inspector của bất kỳ công cụ nào sẽ cập nhật tùy chọn chung; lựa chọn ngôn ngữ riêng của từng avatar không được sử dụng. Không đồng bộ sang máy khác. Cách lưu giấy phép không thay đổi. Nút ngôn ngữ chỉ xuất hiện ở bước xác nhận cài đặt đầu tiên khi chưa lưu ngôn ngữ. Các lần đổi ngôn ngữ sau được thực hiện trong Inspector.

[🌐](../index.html)

## Kiểm tra và điều chỉnh tư thế

Nút “Xem trước” ở từng tư thế trong “Tư thế” cho phép hiển thị tư thế trong Scene. Mở “Hiệu chỉnh hoạt ảnh” để vừa xem trước vừa chỉnh hướng cơ thể và các khớp, rồi lưu lại.

Tìm theo tên tư thế, thêm nhiều hoạt ảnh và đổi thứ tự cũng thực hiện trong “Tư thế”. Hãy tắt hoặc xóa các tư thế không cần.

Xem trước đơn giản không chạy quy trình dựng MA và NDMF, nên hãy kiểm tra cả trạng thái cuối cùng, gồm trang phục và các công cụ khác, sau khi dựng avatar.

### Hiệu chỉnh theo vóc dáng

Bạn có thể dùng hiệu chỉnh chi tự động đi kèm, nhưng không phải mọi tư thế đều cần IK. Trong màn hình Hiệu chỉnh hoạt ảnh, dùng “Bật hiệu chỉnh chi tự động” cho toàn bộ và “Bật IK tư thế này” cho từng tư thế.

“Ghi IK vào hiệu chỉnh” ghi kết quả tự động hiện tại vào hoạt ảnh hiệu chỉnh mới và tắt IK cho tư thế đó. Sau đó có thể hoàn thiện thủ công. Dùng được khi hiệu chỉnh tự động toàn bộ/tư thế đó đều bật và có thiết lập IK áp dụng được.

### Ảnh biểu tượng tư thế

Bật “Tạo biểu tượng tư thế” trong “Tính năng” để gắn ảnh tư thế vào menu trong trò chơi. Thời gian dựng sẽ tăng thêm tương ứng với việc tạo ảnh. Nếu muốn giảm dung lượng, hãy bật “Giảm kích thước biểu tượng”. Biểu tượng tư thế không được tạo cho Android.

### Độ cao chân và Độ cao sàn

Khi bật các mục muốn dùng trong “Tính năng > Tính năng menu” của Unity, chúng sẽ được thêm vào menu “Cài đặt” trong VRChat.

- **Độ cao chân**: chỉnh độ cao phía chân trong khi giữ nguyên vị trí đầu. Dùng khi chân bị chìm xuống sàn hoặc lơ lửng, hay khi muốn khớp độ cao với đối phương.
- **Độ cao sàn**: di chuyển toàn thân, gồm cả đầu, lên xuống. 50% là độ cao gốc, 0% là thấp hơn 3m, 100% là cao hơn 3m. Muốn trở về như cũ, hãy đưa về khoảng 50%.

### Chế độ chụp

Bạn có thể di chuyển avatar của mình đến vị trí nhìn thấy được, chỉnh hướng rồi chụp ảnh.

1. Bật “Tính năng > Tính năng menu > Chế độ chụp” trong Unity.
2. Trong VRChat, mở “Chế độ chụp” và chọn tư thế muốn dùng bằng “Chọn tư thế”.
3. Dùng “Khoảng cách” để đưa avatar về phía trước tối đa 3m. Khi khoảng cách lớn hơn 0, avatar sẽ quay về phía bạn.
4. Xoay bằng “Hướng”; khi đã chọn được vị trí, bật “Khóa chân” nếu cần. Chân không tự khóa lúc bắt đầu, nên có thể chỉnh vị trí trước khi khóa.
5. Chụp xong, nhấn “Thoát chụp”. Khoảng cách và hướng được đặt lại, khóa chân được mở.

Nếu đã thêm “Tắt cử chỉ” vào menu, bạn cũng có thể đổi hình bàn tay ngay trong chế độ chụp.

Khi chỉ đổi vị trí và hướng trên màn hình của riêng bạn, chế độ chụp không dùng tham số đồng bộ. Nếu muốn người khác cũng thấy cùng vị trí và hướng, hãy bật “Tính năng > Tiện ích > Đồng bộ chế độ chụp” trong Unity.

Nếu đầu của chính bạn bị ẩn khi đến gần khiến khó chụp, hãy bật “Giữ đầu hiển thị trong chế độ chụp”. Thiết lập này áp dụng cho màn hình của bạn trong lúc chụp và trở lại hiển thị bình thường sau khi kết thúc.

### Lật đối xứng và Tắt cử chỉ

- **Lật đối xứng**: bật “Tính năng > Tính năng menu > Lật đối xứng”, rồi đổi trái phải của tư thế bằng menu VRChat.
- **Tắt cử chỉ**: bật “Tính năng > Tính năng menu > Tắt cử chỉ”. Khi bật trong VRChat, hình ngón tay đã đặt trong tư thế vẫn được giữ ngay cả khi bạn nắm tay cầm điều khiển.

### Giảm méo tư thế do hướng đầu

Bật “Tính năng > Tiện ích > Giảm méo tư thế do xoay đầu”. Dùng khi mở khóa đầu mà tư thế cơ thể bị méo do hướng đầu khác với tư thế gốc.

## Tạo trước

Khi lưu kết quả tạo menu và hoạt ảnh bằng “Cập nhật dữ liệu tạo trước”, chúng được dùng lại lúc dựng avatar để xử lý nhanh hơn. Dù không tạo trước, dữ liệu cần thiết vẫn được tạo khi dựng thông thường.

Sau khi thay đổi tư thế hoặc tính năng, hãy xem “Kiểm tra thiết lập” trong Inspector và cập nhật nếu đang dùng tạo trước. Ẩn cảnh báo không làm cập nhật kết quả đã tạo.

## Lưu ý sử dụng

- Không hỗ trợ khóa tư thế khi theo dõi toàn thân.
- Có thể cần chỉnh thêm theo vóc dáng, trang phục và thay đổi avatar.
- Có thể không tích hợp như ý với layer Base đặc biệt hoặc công cụ đổi tư thế khác. Nếu khóa không ổn, kiểm tra “Thiết lập avatar > Tích hợp khóa theo dõi với công cụ khác”.
- Di chuyển/xoay của Chế độ chụp và Độ cao sàn cũng hiệu chỉnh chuyển động mặc định/tùy chỉnh khi chưa chọn tư thế. Kiểm tra góc nhìn và hành vi sau thay chuyển động mặc định trong VRChat trên thiết bị thực.
- “Tắt đung đưa khi đứng yên của VRChat” nhắm chuyển động chờ mặc định, không dừng mọi đung đưa từ nguyên nhân khác.

Khi báo lỗi, cung cấp phiên bản sản phẩm này và Unisaki Posing System, phiên bản Unity, VRChat SDK, Modular Avatar và NDMF, avatar dùng, bước tái hiện và nội dung lỗi Console.

[https://help.unisakistudio.jp/](https://help.unisakistudio.jp/)

## Điều khoản sử dụng

Vui lòng sử dụng sản phẩm này sau khi đồng ý với điều khoản sử dụng được soạn theo giấy phép VN3.

- [日本語 · PDF](../../../Documents/%E5%8F%AF%E6%84%9B%E3%81%84%E5%BA%A7%E3%82%8A%E3%83%84%E3%83%BC%E3%83%AB%E5%88%A9%E7%94%A8%E8%A6%8F%E7%B4%84%EF%BC%88%E6%97%A5%E6%9C%AC%E8%AA%9E%E7%89%88%EF%BC%89.pdf)
- [English · PDF](../../../Documents/KawaiiSettingTermsOfUse%28English%29.pdf)
