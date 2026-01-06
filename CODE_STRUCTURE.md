# 코드 구조 및 연결 관계

이 문서는 Unity C# 프로젝트의 주요 코드들이 어떻게 연결되어 있는지 설명합니다.

## 📋 전체 구조 개요

이 프로젝트는 **턴 기반 전략 게임**으로, 두 가지 주요 행동 단계(Action1, Action2)로 나뉩니다:
- **Action1**: 덱 구성 + 주사위 굴리기
- **Action2**: 카드 사용 + 전투

---

## 🔗 핵심 연결 구조

### 1. **게임 상태 관리 계층** (GameStateMachine)

```
GameStateMachine (Singleton)
├── DiceRoller
├── DeckManager
├── PlayerManager
├── Action2UIUpdater
├── action1UI (GameObject)
└── action2UI (GameObject)
```

**역할**: 게임의 전체 흐름을 상태 머신으로 관리
- `SkillReset` → `SkillSelection` → `DiceRolling` → `ResultAndState` → `Action2_Active`

**주요 연결**:
- `ChangeState()`: 상태 전환 시 관련 매니저들 호출
- `OnDiceRollCompleted()`: 주사위 굴리기 완료 시 호출됨
- `Action2_Active` 상태 전환 시 `PlayerManager.InitializeCost()`, `Action2UIUpdater.UpdateCostUI()` 호출

---

### 2. **데이터 저장 계층** (GameData)

```
GameData (Singleton)
└── diceValueFromAction1 (int)
```

**역할**: Action1에서 Action2로 전달되는 데이터 저장
- `DiceRoller`가 주사위 결과를 `GameData.Instance.diceValueFromAction1`에 저장
- `PlayerManager`가 `InitializeCost()`에서 이 값을 읽어 코스트 초기화

---

### 3. **덱 관리 시스템**

```
BuffDatabase (ScriptableObject)
    ↓ CreateRandomInstance()
BuffData (ScriptableObject)
    ↓ CreateInstance()
ActiveBuff (Class)
    ↓
DeckManager
    ↓ ShowDeck()
SkillButton (UI)
```

**연결 흐름**:
1. `SkillButton` 클릭 → `BuffDatabase.CreateRandomInstance()` 호출
2. `BuffDatabase` → `BuffData.CreateInstance()` → `ActiveBuff` 생성
3. `DeckManager.AddCardToDeck(ActiveBuff)` 호출
4. `DeckManager.OnDeckFull` 이벤트 발생 → `UIManager`에서 구독

**관련 파일**:
- `BuffDatabase.cs`: 버프 데이터베이스 (BuffData 리스트 관리)
- `Reward Manager.cs` (BuffData): ScriptableObject, `CreateInstance()`로 ActiveBuff 생성
- `TutorialInfo/Scripts/BuffTypes.cs` (ActiveBuff): 실제 버프 데이터 클래스
- `DeckManager.cs`: 덱 관리 (ActiveBuff 리스트)
- `UIManager.cs`: `DeckManager.OnDeckFull` 이벤트 구독

---

### 4. **플레이어 관리 시스템**

```
PlayerManager (Singleton)
├── GameData (읽기: InitializeCost)
└── costText (TMP_Text - UI)
```

**역할**: 플레이어의 코스트 관리
- `InitializeCost()`: `GameData.Instance.diceValueFromAction1`에서 초기 코스트 가져옴
- `AddCost()`, `ConsumeCost()`: 코스트 증감
- `UpdateCostUI()`: UI 업데이트

**연결**:
- `Action2UIUpdater`가 `PlayerManager.Instance.GetCurrentCost()` 호출하여 UI 업데이트
- `GameStateMachine`이 `Action2_Active` 상태 전환 시 `PlayerManager.InitializeCost()` 호출

---

### 5. **주사위 시스템**

```
DiceRoller
├── GameData (쓰기: diceValueFromAction1)
└── GameStateMachine (콜백: OnDiceRollCompleted)
```

**연결 흐름**:
1. `GameStateMachine`이 `DiceRolling` 상태로 전환 → `DiceRoller.RollAndDisplayResult()` 호출
2. `DiceRoller`가 주사위 결과를 `GameData.Instance.diceValueFromAction1`에 저장
3. `DiceRoller`가 `GameStateMachine.Instance.OnDiceRollCompleted()` 호출
4. `GameStateMachine`이 `ResultAndState` 상태로 전환

---

### 6. **UI 업데이트 시스템**

#### Action1 UI
- `SkillButton`: 버프 카드를 클릭하여 덱에 추가
- `DeckManager.ShowDeck()`으로 덱 정보 표시

#### Action2 UI
```
Action2UIUpdater
└── PlayerManager (읽기: GetCurrentCost)
```

**연결**:
- `GameStateMachine`이 `Action2_Active` 상태 전환 시 `Action2UIUpdater.UpdateCostUI()` 호출
- `Action2UIUpdater.OnEnable()`에서 자동으로 `UpdateCostUI()` 호출
- `PlayerManager.Instance.GetCurrentCost()`를 읽어 UI 텍스트 업데이트

---

### 7. **스탯 관리 시스템**

#### 플레이어 스탯
```
PlayerStatData (ScriptableObject)
    ↓
PlayerStatManager
├── BuffManager
│   └── activeBuffs: List<ActiveBuff>
└── OnHealthChanged, OnDied (이벤트)
```

**연결**:
- `PlayerStatManager.Buffs`는 `BuffManager` 인스턴스를 가지고 있음
- `GetMaxHP()`, `GetAttack()`, `GetDefense()`는 `BuffManager.GetModifiedStat()`을 사용하여 버프 반영
- `ApplyHealthDelta()`: 체력 증감 처리

#### 적 스탯
```
EnemyStatData (ScriptableObject)
    ↓
EnemyStatManager
├── OnHealthChanged, OnDied (이벤트)
└── EnemyHealthBarUI (구독)
```

**연결**:
- `EnemyHealthBarUI`가 `EnemyStatManager.OnHealthChanged`, `OnDied` 이벤트 구독
- 적이 데미지를 받으면 `EnemyStatManager.HitMonster()` → 이벤트 발생 → UI 업데이트

**CSV 연동**:
- `EnemyStatData`는 Editor에서 CSV 파일을 Import할 수 있음 (`Resources/EnemyStats.csv`)

---

## 🔄 전체 실행 흐름

### Action1 단계
1. **초기화**: `GameStateMachine.Start()` → `SkillReset` 상태
2. **덱 구성**: 
   - `SkillButton` 클릭 → `BuffDatabase` → `ActiveBuff` 생성 → `DeckManager.AddCardToDeck()`
   - 덱이 꽉 차면 `UIManager`에 알림
3. **주사위 굴리기**:
   - 주사위 버튼 클릭 → `GameStateMachine.OnDiceButtonPushed()` → `DiceRolling` 상태
   - `DiceRoller.RollAndDisplayResult()` → 주사위 결과를 `GameData`에 저장
   - `GameStateMachine.OnDiceRollCompleted()` 호출

### Action2 단계
1. **상태 전환**: `GameStateMachine` → `ResultAndState` → `Action2_Active`
2. **UI 전환**: `action1UI` 비활성화, `action2UI` 활성화
3. **코스트 초기화**: 
   - `PlayerManager.InitializeCost()` → `GameData.diceValueFromAction1` 읽기
   - `Action2UIUpdater.UpdateCostUI()` → UI 업데이트
4. **카드 사용**: (향후 구현)
   - 덱에서 카드 선택 → 코스트 소모 → 버프 적용 → `PlayerStatManager.Buffs.Add()`

---

## 📝 주요 디자인 패턴

1. **Singleton 패턴**: `GameStateMachine`, `PlayerManager`, `GameData`
2. **Observer 패턴**: 
   - `DeckManager.OnDeckFull` → `UIManager`
   - `EnemyStatManager.OnHealthChanged` → `EnemyHealthBarUI`
3. **ScriptableObject 패턴**: `BuffData`, `BuffDatabase`, `PlayerStatData`, `EnemyStatData`
4. **State Machine 패턴**: `GameStateMachine`의 상태 관리

---

## ❌ 현재 필요한 부분들 (미구현/미완성)

### 🔴 중요도: 높음 (게임 플레이에 필수)

#### 1. **Action2 카드 사용 시스템**
**현재 상태**: 완전히 미구현
**필요한 것**:
- **ActiveBuff에 코스트 필드 추가**
  - 현재 `ActiveBuff` 클래스에는 `cost` 필드가 없음
  - `BuffData` ScriptableObject에도 코스트 정보 필요
  - 카드 사용 시 `PlayerManager.HasSufficientCost()`, `ConsumeCost()` 호출 필요
  
- **Action2에서 덱 카드 표시 및 선택 UI**
  - Action2 UI에 `DeckManager.ShowDeck()`으로 덱 카드 목록 표시
  - 카드 버튼 클릭 시 해당 카드 사용
  
- **카드 사용 로직 구현**
  ```csharp
  // 필요한 흐름:
  CardButton 클릭 → 코스트 체크 → DeckManager.UseCard() → 
  PlayerManager.ConsumeCost() → PlayerStatManager.Buffs.Add(ActiveBuff)
  ```

**관련 파일**:
- `ActiveBuff` (BuffTypes.cs): 코스트 필드 추가 필요
- `BuffData` (Reward Manager.cs): 코스트 필드 추가 필요
- 새로운 `CardButton` 또는 `Action2CardUI` 스크립트 필요

---

#### 2. **전투 시스템 (플레이어 → 적 공격)**
**현재 상태**: 적을 공격하는 로직이 없음
**필요한 것**:
- 플레이어가 적을 공격하는 함수/버튼
- `PlayerStatManager.GetAttack()` 값을 읽어서 `EnemyStatManager.HitMonster()` 호출
- 공격 시 버프가 적용된 공격력 사용

**예시 구현 위치**:
- `Action2Manager` 또는 새로운 `CombatManager` 클래스
- Action2 UI에 "공격" 버튼 추가

---

#### 3. **게임 루프 (Action2 → Action1 복귀)**
**현재 상태**: Action2가 끝난 후 다시 Action1으로 돌아가는 로직 없음
**필요한 것**:
- `GameStateMachine`에 `EndAction2()` 메서드 추가
- Action2 완료 후 `SkillReset` 상태로 전환
- 덱 초기화 로직 (선택사항)

**현재 문제점**:
- `Action2Manager.StartAction2()`에 주석으로만 표시: `// GameStateMachine.Instance.EndAction2();`
- 실제로 Action2가 언제 끝나는지 정의되지 않음

---

### 🟡 중요도: 중간 (게임 완성도를 위해 필요)

#### 4. **턴 시스템**
**현재 상태**: `BuffManager.EndTurn()` 메서드는 있지만 호출하는 곳이 없음
**필요한 것**:
- 턴이 끝날 때 `PlayerStatManager.Buffs.EndTurn()` 호출
- 버프의 `remainingTurns` 감소 및 만료 처리
- Action2가 끝날 때 호출하거나, 별도 턴 시스템 구현

---

#### 5. **Action2Manager 구현**
**현재 상태**: 빈 구현 (주석만 있음)
**필요한 것**:
- Action2 단계의 로직 통합 관리
- 카드 사용, 전투, 턴 종료 등을 조율
- `GameStateMachine`의 `Action2_Active` 상태에서 호출 필요

**참고**: 현재는 `GameStateMachine`이 직접 `PlayerManager`, `Action2UIUpdater`를 호출하고 있음

---

#### 6. **덱 초기화**
**현재 상태**: `DeckManager`의 덱은 static이므로 영구 보존됨
**필요한 것** (선택사항):
- `GameStateMachine.SkillReset` 상태에서 덱 초기화할지 결정
- 새로운 Action1 시작 시 덱을 비울지, 유지할지

---

### 🟢 중요도: 낮음 (추가 기능/개선)

#### 7. **코스트 부족 시 UI 피드백**
- 코스트가 부족할 때 카드 사용 불가 표시
- 버튼 비활성화 또는 시각적 피드백

#### 8. **PlayerStatManager 참조 추가**
- `GameStateMachine`이 `PlayerStatManager`를 참조하도록 추가
- Action2에서 플레이어 스탯을 확인하거나 표시할 때 필요

#### 9. **적 공격 시스템 (적 → 플레이어)**
- 적이 플레이어를 공격하는 로직 (턴 기반 게임이라면)
- `EnemyStatManager.GetAttack()` → `PlayerStatManager.ApplyHealthDelta()`

#### 10. **버프 UI 표시**
- 현재 활성화된 버프 목록 표시
- `PlayerStatManager.Buffs.activeBuffs`를 UI에 표시

---

## 📋 구현 우선순위 추천

1. **1순위**: Action2 카드 사용 시스템 (코스트 필드 + 카드 선택 UI + 사용 로직)
2. **2순위**: 전투 시스템 (플레이어 공격)
3. **3순위**: 게임 루프 (Action2 → Action1 복귀)
4. **4순위**: Action2Manager 구현 (코드 구조 정리)
5. **5순위**: 턴 시스템 (버프 만료 처리)

---

## 🔌 현재 미사용/미완성 연결 (요약)

1. **Action2Manager**: 현재는 빈 구현 (향후 Action2 로직 추가 예정)
2. **PlayerStatManager ↔ DeckManager**: 덱의 카드를 실제로 사용하는 로직이 아직 구현되지 않음
3. **BuffManager ↔ DeckManager**: 덱에서 카드를 사용하여 버프를 적용하는 연결이 아직 없음
4. **PlayerStatManager ↔ EnemyStatManager**: 플레이어가 적을 공격하는 로직 없음
5. **GameStateMachine 루프**: Action2 완료 후 Action1으로 복귀하는 로직 없음
6. **BuffManager.EndTurn()**: 호출하는 곳이 없음

---

## 📦 파일 위치 요약

- **핵심 매니저**: `Assets/`
  - `GameStateMachine.cs`
  - `PlayerManager.cs`
  - `DeckManager.cs`
  - `DiceRoller.cs`
  - `GameData.cs`
  - `UIManager.cs`
  - `Action2Manager.cs`
  - `Action2UIUpdater.cs`

- **버프 시스템**: `Assets/TutorialInfo/Scripts/`
  - `Reward Manager.cs` (BuffData)
  - `BuffTypes.cs` (ActiveBuff)
  - `BuffManager.cs`

- **데이터**: 
  - `Assets/buffDatabase.cs`
  - `Assets/data/` (PlayerStatData, EnemyStatData)
  - `Assets/Stat Script/` (PlayerStatManager, EnemyStatManager)

- **UI**: 
  - `Assets/SkillButton.cs`
  - `Assets/EnemyHealthBarUI.cs`

