# B2-Unity-Project
B2 유니티 프로젝트

## Version 0.01 - Update Log

### 🔧 주요 변경사항
- 플레이어 이동 및 애니메이션 시스템 구현
- 경험치 시스템 및 레벨업 로직 구축
- ExpBar UI를 통한 경험치 시각화
- GameManager를 통한 전역 관리 구조 도입

### 🧩 구현된 시스템
- **GameManager**  
  전역 게임 흐름과 데이터 상태를 총괄하는 매니저. UI 및 플레이어 시스템과 연동됨.

- **PlayerExp**  
  경험치와 레벨을 관리하며, 경험치가 MAX에 도달하면 자동으로 레벨업 처리.

- **ExpBar**  
  경험치 상태를 반영하는 UI 바. PlayerExp와 연동되어 실시간 업데이트됨.

- **PlayerController**  
  WASD 키 입력으로 플레이어 이동. 이동 방향에 따라 애니메이션 및 Sprite 반전 적용.

### ▶️ 실행 방법
1. Unity 에디터에서 `Assets/Scenes/MainScene.unity` 열기
2. ▶️ 플레이 버튼 클릭
3. WASD 키로 플레이어 이동 확인
4. PlayerExp 컴포넌트에서 경험치 수동 증가 시 ExpBar 및 레벨업 동작 확인 가능
