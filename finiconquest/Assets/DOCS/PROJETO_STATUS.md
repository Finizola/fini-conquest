# Fini Conquista — Status do Projeto

## Visão Geral
RTS / Auto-battler 2D top-down mobile (Android, landscape).  
Engine: Unity 6, URP, New Input System.  
Arte: Tiny Swords (Free Pack) em `Assets/SPRITES E TEXTURES/`.

---

## Cenas (Build Settings)

| Index | Cena | Descrição |
|-------|------|-----------|
| 0 | `MenuPrincipal` | Tela inicial com mapa do mundo |
| 1 | `BattleMap_Floresta` | Floresta Sombria |
| 2 | `BattleMap_Vulcao` | Vulcão |
| 3 | `BattleMap_Neve` | Planície Nevada |
| 4 | `BattleMap_Pantano` | Pântano |
| 5 | `BattleMap_Termopilas` | Termópilas |

**Estrutura de cada cena de batalha:**
- `Main Camera` — ortográfica, size ~6.11
- `Background` — imagem do mapa escalada para preencher a tela
- `EventSystem` — com InputSystemUIInputModule (New Input System)
- `--- Managers ---` — tem BattleHUD anexado (cria botão "< Menu" em runtime)
- `--- Castelos ---`, `--- SpawnPoints ---`, `--- PontosEstrategicos ---`, `--- Unidades ---`, `--- UI ---`

---

## Scripts

### Core
| Script | Descrição |
|--------|-----------|
| `Core/GameStateManager.cs` | Singleton. Estados: Playing, Victory, Defeat. Para o tempo ao mudar estado. |
| `Core/EconomyManager.cs` | Singleton. Gold de ambos os lados. Renda passiva +30 a cada 5s. Eventos UnityEvent<int> para UI. |

### Units
| Script | Descrição |
|--------|-----------|
| `Units/UnitData.cs` | ScriptableObject com stats: goldCost, maxHp, attackDamage, moveSpeed, attackRange, attackCooldown, movementType (Straight/Zigzag/AdvanceAndShoot). |
| `Units/UnitController.cs` | State machine: Marching → Combat → Dead. Detecta inimigos na mesma lane. Zigzag e tiro implementados. |
| `Units/UnitSpawner.cs` | Singleton. 3 spawn points por time (Norte/Centro/Sul). Player spawna à esquerda, Enemy à direita (flipX). |

### Buildings
| Script | Descrição |
|--------|-----------|
| `Buildings/CastleManager.cs` | HP 1000. OnTriggerEnter2D: unidade inimiga causa dano × 5 ao castelo. |
| `Buildings/StrategicPointManager.cs` | Captura por proximidade (radius 1.5). Progresso -1 a +1. Gold +20 a cada 4s quando capturado. |

### AI
| Script | Descrição |
|--------|-----------|
| `AI/AIController.cs` | Spawna unidade aleatória a cada 2.5–4.5s. 50% de chance de escolher a lane onde o player tem mais unidades. |

### UI
| Script | Descrição |
|--------|-----------|
| `UI/UIManager.cs` | TextMeshPro para gold/timer. Sliders para HP dos castelos. Telas de Vitória/Derrota. |
| `UI/RecruitmentPanel.cs` | Botões de lane (Norte/Centro/Sul) + botões de unidade. Touch-friendly. |
| `UI/MenuController.cs` | Anexado ao Canvas do MenuPrincipal. JOGAR = cena aleatória (índices 1–5). SAIR = Application.Quit(). |
| `UI/BattleHUD.cs` | Anexado ao --- Managers --- de cada cena de batalha. Cria botão "< Menu" em runtime (canto superior esquerdo). Volta para cena 0. |

### Editor
| Script | Descrição |
|--------|-----------|
| `Editor/SpritePaletteEditor.cs` | **FiniConquest → Paleta de Sprites**. Navega pelos sprites do pack, clica para colocar na Scene View. Suporta snap, escala, sorting order e agrupamento por parent. |

---

## Prefabs de Unidades
Todos em `Assets/Prefabs/Units/`:
- `Red_Warrior.prefab` / `Blue_Warrior.prefab`
- `Red_Archer.prefab` / `Blue_Archer.prefab`
- `Red_Lancer.prefab` / `Blue_Lancer.prefab`

Cada prefab tem: SpriteRenderer, Animator (controller próprio), CapsuleCollider2D (0.4×0.7), UnitController.

Animações: Idle, Run, Attack (8fps). Triggers: `Idle`, `Run`, `Attack`, `Dead`.

---

## Configurações Técnicas
- **Build Target**: Android, API mínima 24
- **Orientação**: Landscape Left
- **Resolução de referência**: 1920×1080 (Canvas Scaler, Scale with Screen Size, match 0.5)
- **PPU**: 48 para sprites de unidades/castelos, 100 para backgrounds
- **Câmera**: Ortográfica, size ~6.11 (calculado para ver o mapa inteiro)
- **Renderização**: URP

---

## Navegação entre Cenas
```
MenuPrincipal (0)
  └─ JOGAR → BattleMap aleatório (1–5)
  └─ SAIR  → Application.Quit()

BattleMap_* (1–5)
  └─ "< Menu" → MenuPrincipal (0)
```

---

## Ferramenta de Construção de Mapas
**FiniConquest → Paleta de Sprites (Scene Builder)**

1. Abre a cena de batalha que quer montar
2. Abre a paleta pelo menu
3. Filtra por categoria (Edificios, Unidades, Terreno, FX, UI)
4. Clica num sprite → entra em modo de colocação
5. Clica na Scene View para posicionar
6. Shift+arrastar para colocar vários seguidos
7. ESC para sair do modo de colocação

---

## Próximos Passos Sugeridos
- [ ] Criar ScriptableObject assets para as unidades (Infantry_Data, Cavalry_Data, Archer_Data) em `Assets/ScriptableObjects/`
- [ ] Montar cada cena de batalha com a Paleta de Sprites (castelos, torres, decoração)
- [ ] Configurar UnitSpawner com os spawn points nas cenas
- [ ] Configurar AIController com referências aos UnitData
- [ ] Criar Canvas de HUD de batalha (gold, HP dos castelos, timer, botões de recrutamento)
- [ ] Testar build no Android via USB (File → Build Settings → Build & Run)
