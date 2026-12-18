# Phase System - Setup Simples

## Passo a Passo (Modo Simples - SEM ScriptableObjects)

### 1. Criar GameManager

1. Na Hierarchy, clique com botão direito → Create Empty
2. Renomeie para "GameManager"
3. No Inspector, clique em "Add Component" → GameManager

### 2. Criar PhaseController

1. Na Hierarchy, clique com botão direito → Create Empty
2. Renomeie para "PhaseController"  
3. No Inspector, clique em "Add Component" → PhaseController

### 3. Criar as 3 Fases (como filhos de PhaseController)

**A) DefensePhase:**
1. Clique com botão direito em "PhaseController" → Create Empty
2. Renomeie para "DefensePhase"
3. No Inspector:
   - Add Component → DefensePhaseBlock
   - Configure:
     - **Rifleman Prefab**: arraste `Assets/Rifleman.prefab`
     - **Raider Prefab**: arraste `Assets/Prefabs/Enemies/Raider.prefab`
     - **Rifleman Stats**: arraste `Assets/Data/EnemyStats_Rifleman.asset`
     - **Raider Stats**: arraste `Assets/Data/EnemyStats_Raider.asset`
     - **Number Of Waves**: 2
     - **Enemies Per Wave**: 3

**B) TransitionPhase:**
1. Clique com botão direito em "PhaseController" → Create Empty
2. Renomeie para "TransitionPhase"
3. No Inspector:
   - Add Component → TransitionPhaseBlock
   - Configure:
     - **Main Camera**: arraste a Main Camera da Hierarchy
     - **Transition Duration**: 2

**C) ExitPhase:**
1. Clique com botão direito em "PhaseController" → Create Empty
2. Renomeie para "ExitPhase"
3. No Inspector:
   - Add Component → ExitPhaseBlock
   - Configure:
     - **Rifleman Prefab**: arraste `Assets/Rifleman.prefab`
     - **Raider Prefab**: arraste `Assets/Prefabs/Enemies/Raider.prefab`
     - **Rifleman Stats**: arraste `Assets/Data/EnemyStats_Rifleman.asset`
     - **Raider Stats**: arraste `Assets/Data/EnemyStats_Raider.asset`

### 4. Configurar PhaseController

1. Selecione "PhaseController" na Hierarchy
2. No Inspector, em "PhaseController (Script)":
   - **Phases** (array de 3 elementos):
     - Element 0: arraste "DefensePhase" da Hierarchy
     - Element 1: arraste "TransitionPhase" da Hierarchy
     - Element 2: arraste "ExitPhase" da Hierarchy

### 5. Configurar GameManager

1. Selecione "GameManager" na Hierarchy
2. No Inspector:
   - **Player**: arraste o GameObject "Player" da Hierarchy
   - **Phase Controller**: arraste "PhaseController" da Hierarchy
   - **Defeat UI**: deixe vazio por enquanto (vamos criar depois)
   - **Victory UI**: deixe vazio por enquanto

### 6. Testar

Dê Play! O sistema deve:
1. Iniciar com DefensePhase
2. Spawnar Wave 1 (3 inimigos)
3. Após derrotar todos, aguardar 5s
4. Spawnar Wave 2 (4 inimigos)
5. Após derrotar todos, iniciar TransitionPhase
6. Câmera muda para follow mode
7. ExitPhase spawna 6 inimigos no mapa horizontal

## Checklist

- [ ] GameManager criado
- [ ] PhaseController criado
- [ ] DefensePhase criado como filho com prefabs configurados
- [ ] TransitionPhase criado como filho
- [ ] ExitPhase criado como filho com prefabs configurados
- [ ] Array "Phases" do PhaseController preenchido com as 3 fases
- [ ] GameManager referenciando Player e PhaseController
- [ ] Testado - waves funcionando

## Troubleshooting

**"Nada acontece quando dou Play"**
- Verifique se o array "Phases" do PhaseController está preenchido com as 3 fases

**"Inimigos não spawnam"**
- Verifique se DefensePhase tem os prefabs e stats configurados
- Verifique se o Player tem a tag "Player"

**"Erro de NullReference"**
- Verifique se todos os campos obrigatórios estão preenchidos (prefabs, stats)

**"Câmera não muda"**
- Verifique se TransitionPhase tem a Main Camera configurada
