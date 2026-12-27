<img width="1917" height="1062" alt="螢幕擷取畫面 2026-12-27 211855" src="https://github.com/user-attachments/assets/43f9b3e5-67fd-4db4-b7e8-1a85edf0f0a7" /># 1151VR-HW8 雲朵跳躍小遊戲

- GitHub：https://github.com/1151-HW1-414261216-lcj/HW8-Cloud-Jump
- YouTube 示範：[(https://youtu.be/lQkjYqAiGQQ)](https://youtu.be/lQkjYqAiGQQ)

## 專案截圖
<img width="1917" height="1062" alt="螢幕擷取畫面 2026-12-27 211855" src="https://github.com/user-attachments/assets/891f6847-2007-4fde-bf8b-1be64421c6b3" />
<img width="1917" height="1078" alt="螢幕擷取畫面 2026-12-27 211656" src="https://github.com/user-attachments/assets/e32b92e2-7778-4aa9-9596-191ca4e9df5a" />
<img width="1917" height="1076" alt="螢幕擷取畫面 2026-12-27 211703" src="https://github.com/user-attachments/assets/54f0b3e0-0a87-41bb-93b1-29ef5743da00" />

## 製作流程與操作
1. 用 Unity 6 (URP 2D) 做主場景 `SampleScene`，Input Handling 設 Both。
2. 寫好角色移動/跳躍、相機 Y 軸跟隨（`CameraFollowY`）跟終點切換。
3. 建 `ClearScene` 放 TMP 提示文字並掛 `ClearClick` 點擊回主場景，兩個場景都加進 Build Profiles 的 Scene List。
4. 操作：左右鍵移動、空白鍵跳躍、碰旗子進過關畫面、點滑鼠左鍵回主場景。
