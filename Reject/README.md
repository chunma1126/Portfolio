# Reject

> 📌 입국 심사관이 되어 방문자의 서류 · 신체 · 소지품을 검사하고, 모순을 찾아 승인 또는 거부를 판정하는 1인칭 심사 게임입니다.

이 폴더의 코드는 모두 제가 직접 작성한 부분입니다.

---

## 📂 폴더 구조

```
Reject/
├── Core/        # DI, 게임 페이즈, 이벤트, 데이터 로드
├── Monitor/     # 심사용 모니터 (서류, 대조, 매뉴얼, 검사, 조회)
├── NPC/         # 방문자 데이터 · 랜덤 생성 · 등장 흐름
├── Room/        # 심사실 소품 · 아이템
├── Player/      # 입력, 손(잡기 · 사용), 카메라
├── UI/          # 화면 창, 대화, 설정, 엔딩
├── Channel/     # CRT 모니터 채널
└── Audio/       # BGM · SFX
```

---

## 🔹 핵심 구조

### 의존성 · 이벤트 — `Core/DI/`, `Core/GameEvent/`
- **VContainer**로 의존성을 주입하고, 등록은 `GameLifetimeScope` 한 곳에서 시작합니다.
- 시스템 간 통신은 **MessagePipe** 이벤트로 처리합니다. 예: 판정 버튼이 `JudgmentType`을 발행하면 NPC · 모니터가 각자 구독해 반응합니다.

### 게임 흐름 — `Core/Phase/`
- `GamePhase`를 상속한 타이틀 → 브리핑 → 심사 → 심사 종료 페이즈를 `PhaseManager`가 전환하며, 브리핑부터 하루 단위로 반복합니다.

### 심사 대조 — `Monitor/Core/Checker/`, `Monitor/Document/`
- 서류의 모든 항목은 `InspectionFieldSO<T>`를 상속하고, `ICheckTarget.CompareTo()` 하나로 비교 방식을 통일했습니다.
- 플레이어가 두 항목을 고르면 `Checker`가 **불일치 · 일치 · 관련 없음**으로 판별합니다. 날짜처럼 규칙이 다른 항목은 `CompareTo()`만 재정의합니다.
- 서류 창은 `WindowDocument<T>`를 상속해 데이터 타입만 지정하면 추가할 수 있습니다.

### 매뉴얼 규칙 — `Monitor/Manual/`
- 심사 규칙은 `ManualCheckData`(ScriptableObject)에 **대상 조건 + 필수 조건**을 조합해 만듭니다.
- 조건은 `ManualConditionSO`를 상속한 부품(서류 소지, 값 비교, 금지 물품 등)이라, 기존 조건의 조합은 코드 수정 없이 데이터로 추가합니다.

### NPC — `NPC/`
- `NPCFlow`가 등장 → 판정 → 퇴장 → 다음 NPC 순서를 관리합니다.
- 직접 만든 NPC를 배치하고 남은 빈 슬롯은 `NPCRandomGenerator`가 채웁니다. 정상 서류를 먼저 만든 뒤 확률에 따라 오류를 넣는 방식이며, 수치는 `NPCRandomConfig`로 조정합니다.

### 상호작용 — `Player/HandController/`, `Room/`
- 소품과 아이템은 `IGrabAble`(잡기) / `IUseable`(사용 · 취소)만 구현하면 `PlayerHandController`가 종류와 관계없이 처리합니다.
- 사용 중인 대상은 스택으로 쌓아, 취소하면 가장 최근 것부터 차례로 닫힙니다.

### 데이터 — `Core/Data/`
- 대사 · 아이템 · 매뉴얼 등 테이블별 `Repository`가 데이터를 가공하고, 외부에서는 `DataManager`로만 접근합니다.
- 모든 조회는 **UniTask**로 로드 완료를 기다린 뒤 실행되어, 로드 전 접근 문제를 막습니다.
