using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Controls;
using UnityEngine.InputSystem.UI;
using UnityEngine.UI;
using Random = UnityEngine.Random;

namespace Farmerger
{
    public sealed class FarmergerGame : MonoBehaviour
    {
        private const string SaveKey = "farmerger_save_v1";
        private const int SaveVersion = 10;
        private const float ChiliSeedTickInterval = 10f;
        private const float GeneratorDragThresholdFallbackPixels = 28f;
        private const float GeneratorDragThresholdDpiScale = 0.08f;
        private const float GeneratorDragThresholdMinPixels = 28f;
        private const float GeneratorDragThresholdMaxPixels = 56f;
        private const float ItemDragThresholdFallbackPixels = 18f;
        private const float ItemDragThresholdDpiScale = 0.04f;
        private const float ItemDragThresholdMinPixels = 16f;
        private const float ItemDragThresholdMaxPixels = 32f;
        private const int EnergyRestoreLevel1PercentBps = 1500;
        private const int EnergyRestoreLevel2PercentBps = 4000;
        private const int EnergyRestoreLevel3PercentBps = 10000;
        private const int EnergyRestoreOverflowWasteThreshold = 1500;
        private const float ItemCellFill = 0.8f;
        private const bool ShowBoardCellBorders = true;
        private const float BoardColumnSpacingMultiplier = 0.945f;
        private const float BoardRowSpacingMultiplier = 0.965f;
        private const float LivingItemBreathScale = 0.038f;
        private const float LivingItemSquashScale = 0.028f;
        private const float LivingItemBounceCells = 0.042f;
        private const float AnnaIdleBobCells = 0.015f;
        private const float AnnaIdleBobSpeed = 1.85f;
        private const float AnnaIdleTiltDegrees = 2.1f;
        private const float AnnaIdleTiltSpeed = 1.35f;
        private const float BoardAreaBoost = 1.55f;
        private const float BoardBottomBias = 0.8f;
        private const float BoardCameraPadding = 3.65f;
        private const float CameraFramingLift = 0.42f;
        private const float DragonVisualScale = 0.9f;
        private const float DragonBlockScale = 0.9f;
        private const float DragonLiftCells = 0.34f;
        private const float DragonBlockUpwardShiftCells = 0.22f;
        private const float DragonBlockScreenLiftPixels = 20f;
        private const float DragonFeedZoneScale = 0.88f;
        private const float DragonFeedZoneCenterOffsetCells = 0.08f;
        private const float BottomGameplayReservePixels = 8f;
        private const float BottomMenuVisualHeightPixels = 166f;
        private const float BottomMenuMinimumSpacerPixels = 24f;
        private const float BuildRibbonResourceHeightPixels = 88f;
        private const float BuildRibbonOffersHeightPixels = 252f;
        private const float BuildRibbonFooterHeightPixels = 108f;
        private const float BuildRibbonAdditionalCameraDropPixels = 32f;
        private const float BuildRibbonCameraTransitionDuration = 0.18f;
        private const float BottomScreenTopAnchor = 0.82f;
        private const float BottomScreenBottomAnchor = 0.02f;
        private const float QuestNotifierWigglePeriod = 5f;
        private const float QuestNotifierWiggleDuration = 0.72f;
        private const float QuestNotifierWiggleAngle = 18f;
        private const float QuestTierTransitionDuration = 0.24f;
        private const float BoardExpansionPopupDismissDelay = 0.5f;
        private const float BoardExpansionExistingPhaseDuration = 0.32f;
        private const float BoardExpansionLandingDuration = 0.168f;
        private const float BoardExpansionLandingInterval = 0.042f;
        private const float BoardExpansionLandingHeightCells = 2.2f;
        private const float BoardExpansionCameraShakeDuration = 0.16f;
        private const float BoardExpansionCameraShakeAmplitude = 0.09f;
        private const int SelectedItemSortingBoost = 3;
        private const int SelectedCellMarkerSortingOffset = 2;
        private static readonly Color MergePreviewColor = new Color(0.88f, 1f, 0.46f, 0.78f);
        private static readonly Color DragonBarTrackColor = new Color(0.14f, 0.2f, 0.12f, 0.98f);
        private static readonly Color DragonBarFrameColor = new Color(0.23f, 0.32f, 0.14f, 0.98f);
        private static readonly Color DragonBarFillColor = new Color(0.36f, 0.94f, 0.25f, 0.99f);
        private static readonly Color DragonBarGainColor = new Color(0.86f, 1f, 0.58f, 1f);
        private static readonly Color DragonBarLevelUpColor = new Color(1f, 0.87f, 0.36f, 1f);
        private static readonly Color DragonBarHighlightColor = new Color(0.94f, 1f, 0.9f, 0.34f);
        private static readonly Color DragonBarEdgeColor = new Color(1f, 1f, 0.88f, 0.92f);
        private static readonly Color BoardExpansionDustColor = new Color(0.62f, 0.52f, 0.35f, 0.72f);
        private static readonly Color BoardExpansionHighlightColor = new Color(1f, 0.92f, 0.56f, 1f);
        private static readonly Color BottomMenuTabNormalColor = new Color(0.47f, 0.17f, 0.3f, 0.96f);
        private static readonly Color BottomMenuTabActiveColor = new Color(0.66f, 0.22f, 0.42f, 0.99f);
        private static readonly Color BottomMenuTabOutlineColor = new Color(0.9f, 0.72f, 0.26f, 0.95f);
        private static readonly Color BottomMenuTabLabelColor = new Color(0.96f, 0.92f, 0.84f, 1f);
        private static readonly Color BottomMenuSpacerColor = new Color(0.18f, 0.08f, 0.14f, 0.06f);
        private static readonly Color BottomScreenPanelColor = new Color(0.24f, 0.12f, 0.08f, 0.97f);
        private static readonly Color BottomScreenInsetColor = new Color(0.35f, 0.2f, 0.12f, 0.96f);
        private static readonly Color BottomScreenCardColor = new Color(0.53f, 0.2f, 0.45f, 0.97f);
        private static readonly Color BottomScreenAccentColor = new Color(0.87f, 0.72f, 0.32f, 1f);
        private static readonly Color QuestRewardCardColor = new Color(0.29f, 0.52f, 0.3f, 0.98f);
        private static readonly Color QuestTaskCardColor = new Color(0.68f, 0.47f, 0.27f, 0.98f);
        private static readonly Color QuestTaskCardDarkColor = new Color(0.53f, 0.33f, 0.19f, 0.98f);
        private static readonly Color QuestProgressTrackColor = new Color(0.36f, 0.18f, 0.3f, 0.98f);
        private static readonly Color QuestProgressFillColor = new Color(0.22f, 0.64f, 0.95f, 1f);
        private static readonly Color QuestClaimColor = new Color(0.23f, 0.57f, 0.33f, 0.98f);
        private static readonly Color QuestDoneColor = new Color(0.84f, 0.95f, 1f, 1f);
        private static readonly Color HudBubbleFrameColor = new Color(0.55f, 0.32f, 0.11f, 0.98f);
        private static readonly Color HudBubbleFillColor = new Color(1f, 0.91f, 0.68f, 0.98f);
        private static readonly Color HudBubbleTextColor = new Color(0.36f, 0.16f, 0.06f, 1f);
        private static readonly Color HudCurrencyFrameColor = new Color(0.55f, 0.31f, 0.11f, 0.98f);
        private static readonly Color HudCurrencyTrackColor = new Color(0.34f, 0.18f, 0.08f, 0.94f);
        private static readonly Color HudCurrencySeedsFillColor = new Color(0.96f, 0.67f, 0.16f, 1f);
        private static readonly Color HudCurrencyWaterFillColor = new Color(0.16f, 0.61f, 0.94f, 1f);
        private static readonly Color HudCurrencyFertilizerFillColor = new Color(0.28f, 0.68f, 0.22f, 1f);
        private static readonly Color BoardFrameColor = new Color(0.55f, 0.36f, 0.17f, 0.98f);
        private static readonly Color BoardCellFrameColor = new Color(0.65f, 0.45f, 0.24f, 0.98f);
        private static readonly Color ItemShadowColor = new Color(0.19f, 0.1f, 0.04f, 0.28f);
        private static readonly Color BoardCellFillAColor = new Color(0.79f, 0.67f, 0.48f, 0.97f);
        private static readonly Color BoardCellFillBColor = new Color(0.86f, 0.74f, 0.54f, 0.97f);
        private const float DetailPointerCycleSeconds = 0.92f;
        private const float DetailPointerHoldSeconds = 0.075f;
        private const float DetailPointerBackSeconds = 0.56f;
        private const float DetailPointerTravelPixels = 24f;

        [Header("Board")]
        [SerializeField] private int columns = 3;
        [SerializeField] private int rows = 4;
        [SerializeField] private float cellSize = 1.15f;
        [SerializeField] private Vector2 boardCenter = new Vector2(0f, -1.2f);

        [Header("Economy")]
        [SerializeField] private int startingSeeds = 15000;
        [SerializeField] private int startingWater = 0;
        [SerializeField] private int startingFertilizer = 50;
        [SerializeField] private int maxSeeds = 20000;
        [SerializeField] private int maxWater = 15000;
        [SerializeField] private int maxFertilizer = 10000;
        [SerializeField] private int startingStraw = 20;
        [SerializeField] private int startingWood = 0;
        [SerializeField] private int startingStone = 0;
        [SerializeField] private int startingSteel = 0;
        [SerializeField] private int startingGlass = 0;
        [Header("Dragon")]
        [SerializeField] private Vector2 dragonWorldSize = new Vector2(4.8f, 2.75f);
        [SerializeField] private string dragonSpriteResource = "dragon_main";
        [SerializeField] private string dragonCravingSpriteResource = "dragon_crawing";
        [SerializeField] private string dragonFeedSpriteResource = "dragon_feed";
        [SerializeField] private float dragonFeedSpriteDuration = 2.1f;

        private Camera _camera;
        private Transform _backgroundTransform;
        private SpriteRenderer _backgroundRenderer;
        private Sprite _backgroundSprite;
        private Sprite _solidSprite;
        private Sprite _frameSprite;
        private Sprite _gridFrameSprite;
        private Sprite _mergePreviewSprite;
        private Sprite _roundedPanelSprite;
        private Sprite _boardTileSprite;
        private Sprite _boardFrameSprite;
        private Sprite _hudBarSprite;
        private Sprite _itemShadowSprite;
        private Sprite _dragonBarSprite;
        private Sprite _dragonBarFillSprite;
        private Font _uiFont;
        private AudioSource _audioSource;
        private Transform _boardRoot;
        private Transform _itemRoot;
        private Transform _dragonRoot;
        private Transform _dragonBodyTransform;
        private SpriteRenderer _dragonBodyRenderer;
        private Sprite _dragonIdleSprite;
        private Sprite _dragonCravingSprite;
        private Sprite _dragonFeedSprite;
        private Vector3 _dragonBodyBaseScale;
        private Vector3 _dragonBodyBaseLocalPos;
        private Vector3 _dragonBasePos;
        private SpriteRenderer _dragonBarTrackRenderer;
        private SpriteRenderer _dragonBarFillMiniRenderer;
        private SpriteRenderer _dragonBarFillCapRenderer;
        private SpriteRenderer _dragonBarFillRenderer;
        private SpriteRenderer _dragonBarFillBodyRenderer;
        private SpriteRenderer _dragonBarHighlightRenderer;
        private SpriteRenderer _dragonBarEdgeRenderer;
        private TextMesh _dragonLevelText;
        private readonly List<TextMesh> _dragonLevelTexts = new List<TextMesh>(5);
        private float _dragonBarWidth;
        private float _dragonBarHeight;
        private float _dragonBarY;
        private AudioClip _mergeSfx;
        private AudioClip _spawnRustleSfx;
        private AudioClip _dragonFeedSfx;
        private AudioClip _boardExpansionSfx;
        private Sprite _seedPopupSprite;
        private Sprite _waterPopupSprite;
        private SpriteRenderer _cellSelectionRenderer;
        private SpriteRenderer _boardFrameRenderer;
        private Vector3 _cellSelectionBaseScale;

        private ItemInstance[,] _grid;
        private readonly List<ItemInstance> _items = new List<ItemInstance>();
        private readonly Dictionary<string, ItemDefinition> _definitions = new Dictionary<string, ItemDefinition>();
        private readonly Dictionary<string, string> _mergeNext = new Dictionary<string, string>();
        private readonly Dictionary<string, Sprite> _spriteCache = new Dictionary<string, Sprite>();
        private readonly Dictionary<string, Sprite> _uiSpriteCache = new Dictionary<string, Sprite>();
        private readonly Dictionary<Vector2Int, BoardCellView> _boardCellViews = new Dictionary<Vector2Int, BoardCellView>();

        private ItemInstance _selected;
        private ItemInstance _pointerDownItem;
        private ItemInstance _dragItem;
        private Vector2Int _dragStartCell;
        private Vector2 _pointerDownScreenPos;
        private bool _isDragging;
        private bool _uiPointerCaptured;
        private bool _pointerWasPressed;
        private Vector2 _lastPointerScreenPos;
        private bool _busy;

        private int _seeds;
        private int _water;
        private int _fertilizer;
        private int _straw;
        private int _wood;
        private int _stone;
        private int _steel;
        private int _glass;
        private int _dragonLevel;
        private int _dragonXp;
        private float _seedTickTimer;
        private HudRefs _hud;
        private BottomMenuTab _openBottomTab;
        private Coroutine _feedbackRoutine;
        private Coroutine _dragonFeedRoutine;
        private Coroutine _dragonLevelUpHapticsRoutine;
        private Coroutine _dragonProgressRoutine;
        private Coroutine _boardExpansionRoutine;
        private Coroutine _cameraShakeRoutine;
        private Coroutine _cameraViewRoutine;
        private Coroutine _levelUpPopupRoutine;
        private Coroutine _questTierTransitionRoutine;
        private Coroutine _currencyBarGainRoutine;
        private bool _dragonFeedPreviewActive;
        private bool _suppressAutoSave;
        private long _lastSavedUnixSeconds;
        private int _dragonProgressVisualLevel;
        private float _dragonProgressVisualXp;
        private bool _dragonProgressInitialized;
        private int _dragonProgressTargetLevel = -1;
        private int _dragonProgressTargetXp = -1;
        private Vector3 _cameraBasePosition;
        private Vector3 _cameraShakeOffset;
        private float _cameraBaseOrthographicSize;
        private BoardViewMode _boardViewMode;
        private bool _boardExpansionPopupVisible;
        private float _boardExpansionPopupDismissAtTime;
        private bool _boardExpansionPopupDismissArmed;
        private DragonLevelUpResult _pendingBoardExpansionResult;
        private readonly List<MailEntry> _mailQueue = new List<MailEntry>();
        private readonly HashSet<string> _unlockedBuildOfferIds = new HashSet<string>(StringComparer.Ordinal);
        private readonly HashSet<string> _claimedQuestTaskKeys = new HashSet<string>(StringComparer.Ordinal);
        private readonly HashSet<int> _claimedQuestTierRewards = new HashSet<int>();
        private readonly List<RaycastResult> _uiRaycastResults = new List<RaycastResult>(16);
        private readonly Vector3[] _uiRectCorners = new Vector3[4];
        private QuestTierDefinition[] _questTiers;
        private RectTransform _detailLeftPointer;
        private RectTransform _detailRightPointer;
        private Vector2 _detailLeftPointerBasePosition;
        private Vector2 _detailRightPointerBasePosition;
        private int _questGeneratedChiliSeedCount;
        private int _questMergeCount;
        private int _questAnnaTapCount;
        private int _questFeedSeedCount;
        private int _questFeedHayCount;
        private int _questChestOpenCount;
        private int _questCrowDefeatCount;
        private int _questBuiltBarnCount;
        private int _questBuiltSaplingStandCount;
        private int _questHighestHayLevel;
        private int _questHighestChiliLevel;
        private int _questHighestWatermelonLevel;
        private int _questHighestSeedTableLevel;
        private int _questHighestBarnLevel;
        private int _questHighestSaplingStandLevel;
        private int _questHighestSaplingFriendLevel;
        private int _questHighestRoosterLevel;
        private ItemInstance _pendingEnergyRestoreItem;
        private Vector2Int _pendingEnergyRestoreCell;

        private void Start()
        {
            SetupOrientation();
            FarmergerHaptics.Initialize();
            BuildDefinitions();
            BuildQuestDefinitions();
            SaveData loaded = TryLoadSaveData();
            ApplySavedBoardSize(loaded);

            _camera = Camera.main;
            if (_camera == null)
            {
                GameObject go = new GameObject("Main Camera");
                go.tag = "MainCamera";
                _camera = go.AddComponent<Camera>();
                go.AddComponent<AudioListener>();
            }

            ConfigureCamera();
            BuildRuntimeScene();

            if (!TryRestoreSave(loaded))
            {
                StartNewGame();
            }

            TryAutoCompleteCurrentQuestTier(false);
            RefreshHud();
            UpdateSelectionVisuals();
        }

        private void Update()
        {
            AnimateDragon();
            AnimateLivingItems();
            AnimateSelectionPulse();
            AnimateQuestNotifier();
            AnimateMailRewardPreviewGlow();
            AnimateDetailTooltipPointers();
            UpdateMergePreviewHints();
            AdvanceResourceProduction(Time.deltaTime);

            PollPointer(out bool down, out bool held, out bool up, out Vector2 screenPos);
            UpdateLevelUpPopupVisuals();

            if (_boardExpansionPopupVisible)
            {
                HandleLevelUpPopupInput(down, up);
                return;
            }

            bool pointerOverHud = IsPointerOverHud(screenPos);
            if (down)
            {
                _uiPointerCaptured = pointerOverHud;
            }

            if (_uiPointerCaptured)
            {
                if (up)
                {
                    _uiPointerCaptured = false;
                }

                return;
            }

            if (IsGameplayOverlayOpen())
            {
                if (up)
                {
                    _uiPointerCaptured = false;
                }

                return;
            }

            if (_busy)
            {
                return;
            }
            if (down)
            {
                OnPointerDown(screenPos);
            }

            if (held)
            {
                OnPointerHeld(screenPos);
            }

            if (up)
            {
                OnPointerUp(screenPos);
            }
        }

        private void OnApplicationPause(bool pause)
        {
            if (pause)
            {
                SaveState();
                return;
            }

            ResumeOfflineProduction();
        }

        private void OnApplicationFocus(bool hasFocus)
        {
            if (!hasFocus)
            {
                SaveState();
                return;
            }

            ResumeOfflineProduction();
        }

        private void OnApplicationQuit()
        {
            SaveState();
        }

        private void SetupOrientation()
        {
            Application.targetFrameRate = 60;
            Screen.orientation = ScreenOrientation.Portrait;
            Screen.autorotateToPortrait = true;
            Screen.autorotateToPortraitUpsideDown = false;
            Screen.autorotateToLandscapeLeft = false;
            Screen.autorotateToLandscapeRight = false;
        }

        private void EnsureUiEventSystem()
        {
            if (FindFirstObjectByType<EventSystem>() != null)
            {
                return;
            }

            GameObject eventSystemObject = new GameObject("EventSystem");
            eventSystemObject.AddComponent<EventSystem>();
            eventSystemObject.AddComponent<InputSystemUIInputModule>();
            DontDestroyOnLoad(eventSystemObject);
        }

        private void ApplySavedBoardSize(SaveData save)
        {
            Vector2Int startingBoardSize = GetBoardSizeForDragonLevel(1);
            columns = startingBoardSize.x;
            rows = startingBoardSize.y;

            if (save == null)
            {
                return;
            }

            int savedDragonLevel = save.version >= 3 ? Mathf.Max(1, save.dragonLevel) : 1;
            Vector2Int targetBoardSize = GetBoardSizeForDragonLevel(savedDragonLevel);
            int savedItemCount = CountRestorableItems(save);
            if (savedItemCount <= (targetBoardSize.x * targetBoardSize.y))
            {
                columns = targetBoardSize.x;
                rows = targetBoardSize.y;
                return;
            }

            if (save.columns > 0)
            {
                columns = Mathf.Max(save.columns, targetBoardSize.x);
            }

            if (save.rows > 0)
            {
                rows = Mathf.Max(save.rows, targetBoardSize.y);
            }
        }

        private void ConfigureCamera()
        {
            if (_camera == null)
            {
                return;
            }

            _boardViewMode = GetCurrentBoardViewMode();
            ApplyCameraPose(GetCameraPose(columns, rows, _boardViewMode));
            _camera.backgroundColor = new Color(0.15f, 0.2f, 0.27f, 1f);
        }

        private static float GetBottomMenuSpacerPixels()
        {
            float safeAreaBottomInset = Screen.safeArea.yMin;
            return Mathf.Max(BottomMenuMinimumSpacerPixels, safeAreaBottomInset);
        }

        private static float GetBottomMenuTotalPixels()
        {
            return BottomMenuVisualHeightPixels + GetBottomMenuSpacerPixels();
        }

        private static float GetBuildRibbonFooterTotalPixels()
        {
            return BuildRibbonFooterHeightPixels + GetBottomMenuSpacerPixels();
        }

        private static float GetBuildRibbonTotalPixels()
        {
            return BuildRibbonResourceHeightPixels + BuildRibbonOffersHeightPixels + GetBuildRibbonFooterTotalPixels();
        }

        private static float GetBottomGameplayReservePixels(BoardViewMode viewMode)
        {
            float occupiedBottomPixels = viewMode == BoardViewMode.BuildRibbon
                ? GetBuildRibbonTotalPixels()
                : GetBottomMenuTotalPixels();
            return BottomGameplayReservePixels + occupiedBottomPixels;
        }

        private CameraPose GetCameraPose(int boardColumns, int boardRows, BoardViewMode viewMode)
        {
            float boardWorldHeight = Mathf.Max(cellSize, ((boardRows - 1) * GetBoardRowStep()) + cellSize);
            float baseOrthoSize = Mathf.Max(5.85f, (boardWorldHeight * 0.5f) + BoardCameraPadding);
            float boostedOrthoSize = baseOrthoSize / Mathf.Sqrt(BoardAreaBoost);
            float verticalBias = (baseOrthoSize - boostedOrthoSize) * BoardBottomBias;
            float bottomReserveRatio = Mathf.Clamp01(GetBottomGameplayReservePixels(viewMode) / Mathf.Max(1f, Screen.height));
            float framedOrthoSize = boostedOrthoSize / Mathf.Max(0.01f, 1f - bottomReserveRatio);
            float reservedWorldHeight = framedOrthoSize * 2f * bottomReserveRatio;
            float extraDrop = viewMode == BoardViewMode.BuildRibbon
                ? (BuildRibbonAdditionalCameraDropPixels / Mathf.Max(1f, Screen.height)) * (framedOrthoSize * 2f)
                : 0f;

            return new CameraPose
            {
                position = new Vector3(
                    boardCenter.x,
                    boardCenter.y + 0.8f + verticalBias + CameraFramingLift - (reservedWorldHeight * 0.5f) - extraDrop,
                    -10f),
                orthographicSize = framedOrthoSize
            };
        }

        private bool IsBuildRibbonOpen()
        {
            return _openBottomTab == BottomMenuTab.Build;
        }

        private BoardViewMode GetCurrentBoardViewMode()
        {
            return IsBuildRibbonOpen() ? BoardViewMode.BuildRibbon : BoardViewMode.Default;
        }

        private float ScreenPixelsToWorldY(float pixels)
        {
            if (_camera == null || Screen.height <= 0)
            {
                return 0f;
            }

            return (pixels / Screen.height) * (_camera.orthographicSize * 2f);
        }

        private bool IsBottomScreenOpen()
        {
            return _openBottomTab == BottomMenuTab.Shop
                || _openBottomTab == BottomMenuTab.Mail
                || _openBottomTab == BottomMenuTab.Quest;
        }

        private bool IsGameplayOverlayOpen()
        {
            return IsBottomScreenOpen() || IsBuildRibbonOpen();
        }

        private bool IsPointerOverHud(Vector2 screenPos)
        {
            if (_hud == null || _hud.raycaster == null || EventSystem.current == null)
            {
                return false;
            }

            PointerEventData eventData = new PointerEventData(EventSystem.current)
            {
                position = screenPos
            };

            _uiRaycastResults.Clear();
            _hud.raycaster.Raycast(eventData, _uiRaycastResults);
            return _uiRaycastResults.Count > 0;
        }

        private void ApplyCameraPose(CameraPose pose)
        {
            if (_camera == null)
            {
                return;
            }

            _cameraBasePosition = pose.position;
            _cameraBaseOrthographicSize = pose.orthographicSize;
            ApplyCameraTransform();
        }

        private void ApplyCameraTransform()
        {
            if (_camera == null)
            {
                return;
            }

            _camera.orthographic = true;
            _camera.orthographicSize = _cameraBaseOrthographicSize;
            _camera.transform.position = _cameraBasePosition + _cameraShakeOffset;
            RefreshBackgroundLayout();
        }

        private static CameraPose LerpCameraPose(CameraPose from, CameraPose to, float t)
        {
            return new CameraPose
            {
                position = Vector3.Lerp(from.position, to.position, t),
                orthographicSize = Mathf.Lerp(from.orthographicSize, to.orthographicSize, t)
            };
        }

        private void RefreshBoardViewMode(bool animated)
        {
            BoardViewMode targetMode = GetCurrentBoardViewMode();
            if (_boardViewMode == targetMode)
            {
                return;
            }

            _boardViewMode = targetMode;
            CameraPose targetPose = GetCameraPose(columns, rows, targetMode);

            if (!animated || _camera == null)
            {
                if (_cameraViewRoutine != null)
                {
                    StopCoroutine(_cameraViewRoutine);
                    _cameraViewRoutine = null;
                }

                ApplyCameraPose(targetPose);
                return;
            }

            if (_cameraViewRoutine != null)
            {
                StopCoroutine(_cameraViewRoutine);
            }

            _cameraViewRoutine = StartCoroutine(AnimateCameraPoseTransition(targetPose, BuildRibbonCameraTransitionDuration));
        }

        private IEnumerator AnimateCameraPoseTransition(CameraPose targetPose, float duration)
        {
            CameraPose startPose = new CameraPose
            {
                position = _cameraBasePosition,
                orthographicSize = _cameraBaseOrthographicSize
            };

            float t = 0f;
            while (t < duration)
            {
                t += Time.unscaledDeltaTime;
                float p = Mathf.Clamp01(t / Mathf.Max(0.01f, duration));
                float eased = 1f - Mathf.Pow(1f - p, 3f);
                CameraPose pose = LerpCameraPose(startPose, targetPose, eased);
                _cameraBasePosition = pose.position;
                _cameraBaseOrthographicSize = pose.orthographicSize;
                ApplyCameraTransform();
                yield return null;
            }

            ApplyCameraPose(targetPose);
            _cameraViewRoutine = null;
        }

        private void BuildRuntimeScene()
        {
            _solidSprite = BuildSolidSprite();
            _frameSprite = BuildFrameSprite(20, 3);
            _gridFrameSprite = BuildFrameSprite(20, 1);
            _mergePreviewSprite = BuildMergePreviewSprite(80, 0.44f, 0.92f);
            _roundedPanelSprite = BuildRoundedPanelSprite(32, 6, 8);
            _boardTileSprite = BuildRoundedPanelSprite(192, 22, 32);
            _boardFrameSprite = BuildRoundedPanelSprite(192, 28, 32);
            _hudBarSprite = BuildRoundedPanelSprite(192, 54, 52);
            _itemShadowSprite = BuildSoftEllipseSprite(128, 64);
            _dragonBarSprite = BuildRoundedPanelSprite(96, 30, 30);
            _dragonBarFillSprite = BuildLeftRoundedBarSprite(96, 30);
            _backgroundSprite = Resources.Load<Sprite>("Farmerger/UI/background");
            _uiFont = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            if (_uiFont == null)
            {
                Debug.LogWarning("LegacyRuntime font was not found for Farmerger HUD.");
            }

            BuildBackground();

            _boardRoot = new GameObject("BoardRoot").transform;
            _boardRoot.SetParent(transform);
            _itemRoot = new GameObject("ItemRoot").transform;
            _itemRoot.SetParent(transform);
            _grid = new ItemInstance[columns, rows];

            BuildBoardCells();
            BuildCellSelectionMarker();
            BuildDragon();
            BuildAudio();
            TryLoadUiSprite("currency_seed_icon", out _seedPopupSprite);
            TryLoadUiSprite("currency_water_icon", out _waterPopupSprite);
            _hud = BuildHud();
            EnsureUiEventSystem();
        }

        private void BuildBackground()
        {
            if (_camera == null)
            {
                return;
            }

            if (_backgroundSprite == null)
            {
                return;
            }

            if (_backgroundTransform != null)
            {
                RefreshBackgroundLayout();
                return;
            }

            GameObject background = new GameObject("Background");
            background.transform.SetParent(transform);
            _backgroundTransform = background.transform;

            _backgroundRenderer = background.AddComponent<SpriteRenderer>();
            _backgroundRenderer.sprite = _backgroundSprite;
            _backgroundRenderer.color = Color.white;
            _backgroundRenderer.sortingOrder = -50;

            RefreshBackgroundLayout();
        }

        private void RefreshBackgroundLayout()
        {
            if (_camera == null || _backgroundTransform == null || _backgroundSprite == null)
            {
                return;
            }

            float worldHeight = _camera.orthographicSize * 2f;
            float worldWidth = worldHeight * _camera.aspect;
            _backgroundTransform.position = new Vector3(_camera.transform.position.x, _camera.transform.position.y, 0f);
            _backgroundTransform.localScale = FillSpriteToSize(_backgroundSprite, new Vector2(worldWidth, worldHeight));
        }

        private void BuildBoardCells()
        {
            SyncBoardCellViews(true);
        }

        private void SyncBoardCellViews(bool immediate)
        {
            SyncBoardFrame();

            List<Vector2Int> cellsToRemove = new List<Vector2Int>();
            foreach (KeyValuePair<Vector2Int, BoardCellView> pair in _boardCellViews)
            {
                if (!IsCellValid(pair.Key))
                {
                    cellsToRemove.Add(pair.Key);
                }
            }

            for (int i = 0; i < cellsToRemove.Count; i++)
            {
                DestroyBoardCellView(cellsToRemove[i]);
            }

            for (int y = 0; y < rows; y++)
            {
                for (int x = 0; x < columns; x++)
                {
                    Vector2Int cell = new Vector2Int(x, y);
                    BoardCellView view = EnsureBoardCellView(cell);
                    if (view == null || view.root == null)
                    {
                        continue;
                    }

                    view.fillColor = GetBoardCellFillColor(cell);
                    view.borderColor = GetBoardCellBorderColor();
                    view.fill.color = view.fillColor;
                    view.border.color = view.borderColor;
                    view.fill.transform.localScale = GetBoardCellFillScale();
                    view.border.transform.localScale = GetBoardCellBorderScale();
                    view.root.position = CellToWorld(cell);
                    view.root.localScale = Vector3.one;
                }
            }
        }

        private BoardCellView EnsureBoardCellView(Vector2Int cell)
        {
            if (_boardCellViews.TryGetValue(cell, out BoardCellView existing) && existing != null && existing.root != null)
            {
                return existing;
            }

            if (_boardRoot == null)
            {
                return null;
            }

            GameObject cellObject = new GameObject($"Cell_{cell.x}_{cell.y}");
            cellObject.transform.SetParent(_boardRoot);
            cellObject.transform.position = CellToWorld(cell);
            cellObject.transform.localScale = Vector3.one;

            GameObject fillObject = new GameObject("Fill");
            fillObject.transform.SetParent(cellObject.transform);
            fillObject.transform.localPosition = Vector3.zero;
            fillObject.transform.localScale = GetBoardCellFillScale();
            SpriteRenderer fill = fillObject.AddComponent<SpriteRenderer>();
            fill.sprite = _boardTileSprite != null ? _boardTileSprite : (_roundedPanelSprite != null ? _roundedPanelSprite : _solidSprite);
            fill.sortingOrder = 1;
            fill.color = GetBoardCellFillColor(cell);

            GameObject border = new GameObject("Border");
            border.transform.SetParent(cellObject.transform);
            border.transform.localPosition = Vector3.zero;
            border.transform.localScale = GetBoardCellBorderScale();
            SpriteRenderer borderRenderer = border.AddComponent<SpriteRenderer>();
            borderRenderer.sprite = _boardTileSprite != null ? _boardTileSprite : (_roundedPanelSprite != null ? _roundedPanelSprite : _gridFrameSprite);
            borderRenderer.sortingOrder = 0;
            borderRenderer.color = GetBoardCellBorderColor();
            borderRenderer.enabled = ShowBoardCellBorders;

            BoardCellView created = new BoardCellView
            {
                cell = cell,
                root = cellObject.transform,
                fill = fill,
                border = borderRenderer,
                fillColor = fill.color,
                borderColor = borderRenderer.color
            };

            _boardCellViews[cell] = created;
            return created;
        }

        private void SyncBoardFrame()
        {
            if (_boardRoot == null)
            {
                return;
            }

            EnsureBoardFrameRenderer();
            SetBoardFrameSize(GetBoardFrameSize());
        }

        private void EnsureBoardFrameRenderer()
        {
            if (_boardRoot == null)
            {
                return;
            }

            if (_boardFrameRenderer == null)
            {
                GameObject frame = new GameObject("BoardFrame");
                frame.transform.SetParent(_boardRoot);
                frame.transform.localScale = Vector3.one;
                _boardFrameRenderer = frame.AddComponent<SpriteRenderer>();
                _boardFrameRenderer.sprite = _boardFrameSprite != null ? _boardFrameSprite : (_roundedPanelSprite != null ? _roundedPanelSprite : _solidSprite);
                _boardFrameRenderer.sortingOrder = -1;
                _boardFrameRenderer.color = BoardFrameColor;
            }
        }

        private void SetBoardFrameSize(Vector2 size)
        {
            if (_boardFrameRenderer == null)
            {
                EnsureBoardFrameRenderer();
            }

            if (_boardFrameRenderer == null)
            {
                return;
            }

            _boardFrameRenderer.transform.position = boardCenter;
            _boardFrameRenderer.drawMode = SpriteDrawMode.Sliced;
            _boardFrameRenderer.size = size;
        }

        private void DestroyBoardCellView(Vector2Int cell)
        {
            if (!_boardCellViews.TryGetValue(cell, out BoardCellView view))
            {
                return;
            }

            if (view != null && view.root != null)
            {
                Destroy(view.root.gameObject);
            }

            _boardCellViews.Remove(cell);
        }

        private Color GetBoardCellFillColor(Vector2Int cell)
        {
            return (cell.x + cell.y) % 2 == 0
                ? BoardCellFillAColor
                : BoardCellFillBColor;
        }

        private static Color GetBoardCellBorderColor()
        {
            return ShowBoardCellBorders
                ? BoardCellFrameColor
                : new Color(0f, 0f, 0f, 0f);
        }

        private Vector3 GetBoardCellFillScale()
        {
            return Vector3.one * (cellSize * 0.925f);
        }

        private Vector3 GetBoardCellBorderScale()
        {
            return Vector3.one * (cellSize * 0.972f);
        }

        private Vector2 GetBoardFrameSize()
        {
            return GetBoardFrameSize(columns, rows);
        }

        private Vector2 GetBoardFrameSize(int boardColumns, int boardRows)
        {
            float width = Mathf.Max(0, boardColumns - 1) * GetBoardColumnStep() + (cellSize * 1.045f);
            float height = Mathf.Max(0, boardRows - 1) * GetBoardRowStep() + (cellSize * 1.045f);
            return new Vector2(width, height);
        }

        private void BuildCellSelectionMarker()
        {
            GameObject marker = new GameObject("CellSelectionMarker");
            marker.transform.SetParent(_boardRoot);
            marker.transform.position = new Vector3(0f, 0f, 0f);
            _cellSelectionBaseScale = Vector3.one * (cellSize * 1.03f);
            marker.transform.localScale = _cellSelectionBaseScale;

            _cellSelectionRenderer = marker.AddComponent<SpriteRenderer>();
            _cellSelectionRenderer.sprite = _frameSprite;
            _cellSelectionRenderer.color = new Color(1f, 0.92f, 0.34f, 0.96f);
            _cellSelectionRenderer.sortingOrder = 35;
            _cellSelectionRenderer.enabled = false;
        }

        private void BuildDragon()
        {
            if (_dragonLevel <= 0)
            {
                _dragonLevel = 1;
            }

            _dragonRoot = new GameObject("DragonRoot").transform;
            _dragonRoot.SetParent(transform);
            _dragonRoot.localScale = Vector3.one * DragonBlockScale;

            Vector2 dragonRenderSize = GetDragonRenderSize();
            _dragonBasePos = GetDragonBasePosition(columns, rows);
            _dragonRoot.position = _dragonBasePos;

            GameObject body = new GameObject("Dragon");
            body.transform.SetParent(_dragonRoot);
            body.transform.localPosition = Vector3.zero;
            SpriteRenderer bodyRenderer = body.AddComponent<SpriteRenderer>();
            bodyRenderer.sortingOrder = 4;
            _dragonBodyRenderer = bodyRenderer;

            if (TryLoadDragonSprite(out Sprite dragonSprite))
            {
                bodyRenderer.sprite = dragonSprite;
                bodyRenderer.color = Color.white;
                _dragonBodyBaseScale = FitSpriteToSize(dragonSprite, dragonRenderSize);
                body.transform.localScale = _dragonBodyBaseScale;
            }
            else
            {
                bodyRenderer.sprite = _solidSprite;
                bodyRenderer.color = new Color(0.24f, 0.74f, 0.43f, 1f);
                _dragonBodyBaseScale = new Vector3(cellSize * 2.6f, cellSize * 1.55f, 1f) * DragonVisualScale;
                body.transform.localScale = _dragonBodyBaseScale;
            }

            _dragonIdleSprite = bodyRenderer.sprite;
            if (!TryLoadUiSprite(dragonCravingSpriteResource, out _dragonCravingSprite))
            {
                _dragonCravingSprite = _dragonIdleSprite;
            }

            if (!TryLoadUiSprite(dragonFeedSpriteResource, out _dragonFeedSprite))
            {
                _dragonFeedSprite = _dragonIdleSprite;
            }

            _dragonBodyTransform = body.transform;
            _dragonBodyBaseLocalPos = body.transform.localPosition;

            GameObject label = new GameObject("DragonLabel");
            label.transform.SetParent(_dragonRoot);
            label.transform.localPosition = new Vector3(0f, -cellSize * 0.62f, 0f);
            CreateOutlinedTextMesh(
                label.transform,
                "Hungry Dragon",
                64,
                0.06f,
                new Color(0.94f, 0.98f, 0.92f, 1f),
                new Color(0.02f, 0.02f, 0.03f, 0.98f),
                cellSize * 0.03f,
                6);

            _dragonBarWidth = cellSize * 2.35f;
            _dragonBarHeight = cellSize * 0.19f;
            _dragonBarY = -cellSize * 1.12f;

            Vector2 barTrackSize = new Vector2(_dragonBarWidth, _dragonBarHeight);
            Vector2 barFrameSize = new Vector2(_dragonBarWidth + (cellSize * 0.16f), _dragonBarHeight + (cellSize * 0.1f));
            CreateDragonBarRenderer("DragonBarFrame", _dragonRoot, new Vector3(0f, _dragonBarY, 0f), barFrameSize, DragonBarFrameColor, 5);
            _dragonBarTrackRenderer = CreateDragonBarRenderer("DragonBarTrack", _dragonRoot, new Vector3(0f, _dragonBarY, 0f), barTrackSize, DragonBarTrackColor, 6);
            _dragonBarFillMiniRenderer = CreateDragonBarRenderer(
                "DragonBarFillMini",
                _dragonRoot,
                new Vector3(0f, _dragonBarY, 0f),
                new Vector2(_dragonBarHeight, _dragonBarHeight),
                DragonBarFillColor,
                7,
                _dragonBarSprite,
                false);
            _dragonBarFillCapRenderer = CreateDragonBarRenderer(
                "DragonBarFillCap",
                _dragonRoot,
                new Vector3(0f, _dragonBarY, 0f),
                new Vector2(_dragonBarHeight, _dragonBarHeight),
                DragonBarFillColor,
                8,
                _dragonBarSprite,
                false);
            _dragonBarFillRenderer = CreateDragonBarRenderer(
                "DragonBarFillBody",
                _dragonRoot,
                new Vector3(0f, _dragonBarY, 0f),
                new Vector2(_dragonBarWidth, _dragonBarHeight),
                DragonBarFillColor,
                8,
                _solidSprite,
                false);
            _dragonBarFillBodyRenderer = CreateDragonBarRenderer(
                "DragonBarFillInner",
                _dragonRoot,
                new Vector3(0f, _dragonBarY + (_dragonBarHeight * 0.04f), 0f),
                new Vector2(_dragonBarWidth, _dragonBarHeight * 0.54f),
                Color.Lerp(DragonBarFillColor, Color.white, 0.16f),
                9,
                _solidSprite,
                false);
            _dragonBarHighlightRenderer = CreateDragonBarRenderer(
                "DragonBarHighlight",
                _dragonRoot,
                new Vector3(0f, _dragonBarY + (_dragonBarHeight * 0.18f), 0f),
                new Vector2(_dragonBarWidth, _dragonBarHeight * 0.24f),
                DragonBarHighlightColor,
                10,
                _solidSprite,
                false);
            _dragonBarEdgeRenderer = CreateDragonBarRenderer(
                "DragonBarEdge",
                _dragonRoot,
                new Vector3(0f, _dragonBarY, 0f),
                new Vector2(cellSize * 0.04f, _dragonBarHeight * 0.84f),
                DragonBarEdgeColor,
                11,
                _solidSprite,
                false);

            GameObject levelLabel = new GameObject("DragonLevelLabel");
            levelLabel.transform.SetParent(_dragonRoot);
            levelLabel.transform.localPosition = new Vector3(dragonRenderSize.x * 0.31f, cellSize * 0.72f, 0f);
            _dragonLevelTexts.Clear();
            _dragonLevelTexts.AddRange(CreateOutlinedTextMeshes(
                levelLabel.transform,
                "Lv 1",
                54,
                0.05f,
                new Color(0.95f, 0.97f, 0.92f, 1f),
                new Color(0.02f, 0.02f, 0.03f, 0.98f),
                cellSize * 0.022f,
                11,
                TextAnchor.MiddleCenter,
                TextAlignment.Center,
                FontStyle.Bold));
            _dragonLevelText = _dragonLevelTexts[_dragonLevelTexts.Count - 1];

            if (_dragonBarFillMiniRenderer != null)
            {
                _dragonBarFillMiniRenderer.enabled = false;
            }

            if (_dragonBarFillCapRenderer != null)
            {
                _dragonBarFillCapRenderer.enabled = false;
            }

            if (_dragonBarFillRenderer != null)
            {
                _dragonBarFillRenderer.enabled = false;
            }

            if (_dragonBarFillBodyRenderer != null)
            {
                _dragonBarFillBodyRenderer.enabled = false;
            }

            if (_dragonBarHighlightRenderer != null)
            {
                _dragonBarHighlightRenderer.enabled = false;
            }

            if (_dragonBarEdgeRenderer != null)
            {
                _dragonBarEdgeRenderer.enabled = false;
            }

            RefreshDragonProgress(true);
        }

        private void BuildAudio()
        {
            _audioSource = GetComponent<AudioSource>();
            if (_audioSource == null)
            {
                _audioSource = gameObject.AddComponent<AudioSource>();
            }

            _audioSource.playOnAwake = false;
            _audioSource.spatialBlend = 0f;
            _audioSource.loop = false;
            _audioSource.volume = 0.9f;

            _spawnRustleSfx = BuildSpawnRustleSfxClip();
            _mergeSfx = BuildSfxClip("MergeSfx", 420f, 760f, 0.18f, 0.28f, 0.18f);
            _dragonFeedSfx = BuildSfxClip("DragonFeedSfx", 260f, 520f, 0.22f, 0.26f, 0.2f);
            _boardExpansionSfx = BuildImpactSfxClip("BoardExpansionSfx", 105f, 68f, 0.2f, 0.24f, 0.18f);
        }

        private AudioClip BuildSfxClip(string clipName, float startFrequency, float endFrequency, float duration, float amplitude, float overtoneMix)
        {
            const int sampleRate = 22050;
            int sampleCount = Mathf.Max(1, Mathf.CeilToInt(duration * sampleRate));
            float[] data = new float[sampleCount];
            float phase = 0f;

            for (int i = 0; i < sampleCount; i++)
            {
                float t = i / (float)sampleRate;
                float progress = sampleCount > 1 ? i / (float)(sampleCount - 1) : 1f;
                float frequency = Mathf.Lerp(startFrequency, endFrequency, progress);
                phase += (2f * Mathf.PI * frequency) / sampleRate;

                float envelope = Mathf.Sin(progress * Mathf.PI);
                float sample = Mathf.Sin(phase) + (Mathf.Sin(phase * 2.03f) * overtoneMix);
                data[i] = sample * envelope * amplitude;
            }

            AudioClip clip = AudioClip.Create(clipName, sampleCount, 1, sampleRate, false);
            clip.SetData(data, 0);
            return clip;
        }

        private AudioClip BuildNoiseSfxClip(string clipName, float duration, float amplitude, float response)
        {
            const int sampleRate = 22050;
            int sampleCount = Mathf.Max(1, Mathf.CeilToInt(duration * sampleRate));
            float[] data = new float[sampleCount];
            System.Random random = new System.Random(clipName.GetHashCode());
            float filteredNoise = 0f;
            float smoothedNoise = 0f;

            for (int i = 0; i < sampleCount; i++)
            {
                float progress = sampleCount > 1 ? i / (float)(sampleCount - 1) : 1f;
                float envelope = Mathf.Pow(Mathf.Sin(progress * Mathf.PI), 1.65f);
                float noiseTarget = ((float)random.NextDouble() * 2f) - 1f;
                filteredNoise = Mathf.Lerp(filteredNoise, noiseTarget, response);
                smoothedNoise = Mathf.Lerp(smoothedNoise, filteredNoise, 0.18f);
                data[i] = smoothedNoise * envelope * amplitude;
            }

            AudioClip clip = AudioClip.Create(clipName, sampleCount, 1, sampleRate, false);
            clip.SetData(data, 0);
            return clip;
        }

        private AudioClip BuildSpawnRustleSfxClip()
        {
            const int sampleRate = 22050;
            const float duration = 0.22f;
            int sampleCount = Mathf.Max(1, Mathf.CeilToInt(duration * sampleRate));
            float[] data = new float[sampleCount];
            System.Random random = new System.Random("SpawnWhooshSoft".GetHashCode());
            float filteredNoise = 0f;
            float airyNoise = 0f;
            float phase = 0f;

            for (int i = 0; i < sampleCount; i++)
            {
                float progress = sampleCount > 1 ? i / (float)(sampleCount - 1) : 1f;
                float attack = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(progress / 0.12f));
                float release = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01((1f - progress) / 0.55f));
                float envelope = Mathf.Pow(attack * release, 1.1f);
                float noiseTarget = ((float)random.NextDouble() * 2f) - 1f;
                filteredNoise = Mathf.Lerp(filteredNoise, noiseTarget, 0.14f);
                airyNoise = Mathf.Lerp(airyNoise, filteredNoise, 0.08f);
                float frequency = Mathf.Lerp(1280f, 420f, progress);
                phase += (2f * Mathf.PI * frequency) / sampleRate;
                float whooshTone = Mathf.Sin(phase) * (1f - progress) * 0.42f;
                data[i] = ((airyNoise * 0.58f) + (whooshTone * 0.42f)) * envelope * 0.24f;
            }

            AudioClip clip = AudioClip.Create("SpawnWhooshSoftSfx", sampleCount, 1, sampleRate, false);
            clip.SetData(data, 0);
            return clip;
        }

        private AudioClip BuildImpactSfxClip(string clipName, float startFrequency, float endFrequency, float duration, float amplitude, float noiseMix)
        {
            const int sampleRate = 22050;
            int sampleCount = Mathf.Max(1, Mathf.CeilToInt(duration * sampleRate));
            float[] data = new float[sampleCount];
            System.Random random = new System.Random(clipName.GetHashCode());
            float phase = 0f;
            float filteredNoise = 0f;

            for (int i = 0; i < sampleCount; i++)
            {
                float progress = sampleCount > 1 ? i / (float)(sampleCount - 1) : 1f;
                float envelope = Mathf.Pow(1f - progress, 1.3f) * Mathf.Sin(progress * Mathf.PI);
                float frequency = Mathf.Lerp(startFrequency, endFrequency, progress);
                phase += (2f * Mathf.PI * frequency) / sampleRate;

                float noiseTarget = ((float)random.NextDouble() * 2f) - 1f;
                filteredNoise = Mathf.Lerp(filteredNoise, noiseTarget, 0.28f);
                float tone = Mathf.Sin(phase) + (Mathf.Sin(phase * 0.5f) * 0.35f);
                data[i] = ((tone * (1f - noiseMix)) + (filteredNoise * noiseMix)) * envelope * amplitude;
            }

            AudioClip clip = AudioClip.Create(clipName, sampleCount, 1, sampleRate, false);
            clip.SetData(data, 0);
            return clip;
        }

        private void PlaySfx(AudioClip clip, float volumeScale = 1f)
        {
            if (_audioSource == null || clip == null)
            {
                return;
            }

            _audioSource.PlayOneShot(clip, volumeScale);
        }

        private void AnimateDragon()
        {
            if (_dragonRoot == null || _dragonBodyTransform == null)
            {
                return;
            }

            _dragonRoot.position = _dragonBasePos;
            _dragonBodyTransform.localPosition = _dragonBodyBaseLocalPos + new Vector3(0f, Mathf.Sin(Time.time * 1.6f) * 0.08f, 0f);
        }

        private void AnimateLivingItems()
        {
            for (int i = 0; i < _items.Count; i++)
            {
                ItemInstance item = _items[i];
                if (item == null || item.visualPivot == null || item.visualRoot == null)
                {
                    continue;
                }

                if (_busy || item == _dragItem || !IsLivingItem(item.definition))
                {
                    ResetItemIdleTransform(item);
                    continue;
                }

                float idleMotionScale = item.definition != null ? Mathf.Max(0.01f, item.definition.idleMotionScale) : 1f;
                if (item.definition != null && item.definition.idleAnimationStyle == IdleAnimationStyle.BobTilt)
                {
                    float bob = (Mathf.Sin((Time.time * AnnaIdleBobSpeed) + item.idleMotionOffset) + 1f) * 0.5f;
                    float tilt = Mathf.Sin((Time.time * AnnaIdleTiltSpeed) + (item.idleMotionOffset * 0.91f));
                    item.visualRoot.localScale = item.visualBaseLocalScale;
                    item.visualRoot.localPosition = item.visualBaseLocalPosition;
                    item.visualPivot.localPosition = item.visualPivotBaseLocalPosition + new Vector3(0f, bob * cellSize * AnnaIdleBobCells * idleMotionScale, 0f);
                    item.visualPivot.localRotation = Quaternion.Euler(0f, 0f, tilt * AnnaIdleTiltDegrees * idleMotionScale);
                    continue;
                }

                float wave = Mathf.Sin((Time.time * 2.2f) + item.idleMotionOffset);
                float bounce = (Mathf.Sin((Time.time * 3.1f) + (item.idleMotionOffset * 1.7f)) + 1f) * 0.5f;
                item.visualPivot.localRotation = item.visualPivotBaseLocalRotation;
                item.visualPivot.localPosition = item.visualPivotBaseLocalPosition + new Vector3(0f, bounce * cellSize * LivingItemBounceCells * idleMotionScale, 0f);
                item.visualRoot.localScale = new Vector3(
                    1f - (wave * LivingItemSquashScale * idleMotionScale),
                    1f + (wave * LivingItemBreathScale * idleMotionScale),
                    1f);
                item.visualRoot.localPosition = item.visualBaseLocalPosition;
            }
        }

        private static void ResetItemIdleTransform(ItemInstance item)
        {
            if (item == null)
            {
                return;
            }

            if (item.visualPivot != null)
            {
                item.visualPivot.localPosition = item.visualPivotBaseLocalPosition;
                item.visualPivot.localRotation = item.visualPivotBaseLocalRotation;
            }

            if (item.visualRoot != null)
            {
                item.visualRoot.localScale = item.visualBaseLocalScale;
                item.visualRoot.localPosition = item.visualBaseLocalPosition;
            }
        }

        private static bool IsLivingItem(ItemDefinition definition)
        {
            return definition != null && definition.isLiving;
        }

        private void BuildDefinitions()
        {
            _definitions.Clear();
            _mergeNext.Clear();

            Register(new ItemDefinition
            {
                id = "seed_table_1",
                name = "Seed Table",
                description = "Tap once to select. Tap again to spawn chili seeds at a higher seed cost.",
                type = ItemType.Generator,
                level = 1,
                spawnCost = 250,
                spawnItemId = "chili_1",
                spriteResource = "seed_table_1",
                color = new Color(0.79f, 0.63f, 0.38f, 1f),
                shortLabel = "GEN",
                visualScale = 1.14f
            });

            Register(new ItemDefinition
            {
                id = "seed_table_2",
                name = "Seed Table",
                description = "A merged seed table that can drop chili or watermelon starters.",
                type = ItemType.Generator,
                level = 2,
                spawnCost = 300,
                spawnItemId = "chili_1",
                spawnPoolIds = new[] { "chili_1", "watermelon_1" },
                spawnPoolWeights = new[] { 1, 1 },
                spriteResource = "seed_table_1",
                color = new Color(0.79f, 0.63f, 0.38f, 1f),
                shortLabel = "GEN2",
                visualScale = 1.14f
            });

            Register(new ItemDefinition
            {
                id = "seed_table_3",
                name = "Seed Table",
                description = "An upgraded seed table that can drop chili or watermelon starters.",
                type = ItemType.Generator,
                level = 3,
                spawnCost = 400,
                spawnItemId = "chili_1",
                spawnPoolIds = new[] { "chili_1", "watermelon_1" },
                spawnPoolWeights = new[] { 1, 1 },
                spriteResource = "seed_table_1",
                color = new Color(0.79f, 0.63f, 0.38f, 1f),
                shortLabel = "GEN3",
                visualScale = 1.14f
            });

            Register(new ItemDefinition
            {
                id = "seed_table_4",
                name = "Seed Table",
                description = "A well-stocked seed table that can drop chili or watermelon starters.",
                type = ItemType.Generator,
                level = 4,
                spawnCost = 500,
                spawnItemId = "chili_1",
                spawnPoolIds = new[] { "chili_1", "watermelon_1" },
                spawnPoolWeights = new[] { 1, 1 },
                spriteResource = "seed_table_1",
                color = new Color(0.79f, 0.63f, 0.38f, 1f),
                shortLabel = "GEN4",
                visualScale = 1.14f
            });

            Register(new ItemDefinition
            {
                id = "seed_table_5",
                name = "Seed Table",
                description = "A premium seed table that can drop chili or watermelon starters.",
                type = ItemType.Generator,
                level = 5,
                spawnCost = 700,
                spawnItemId = "chili_1",
                spawnPoolIds = new[] { "chili_1", "watermelon_1" },
                spawnPoolWeights = new[] { 1, 1 },
                spriteResource = "seed_table_1",
                color = new Color(0.79f, 0.63f, 0.38f, 1f),
                shortLabel = "GEN5",
                visualScale = 1.14f
            });

            Register(new ItemDefinition
            {
                id = "farm_girl",
                name = "Anna the Farm Girl",
                description = "Growth plants. Loves flowers and dragons.",
                type = ItemType.Support,
                level = 0,
                spriteResource = "farm_girl",
                color = Color.white,
                visualScale = 1.06f,
                visualHeightScale = 1.56f,
                alignToCellBottom = true,
                visualBottomInsetCells = 0.12f,
                idleMotionScale = 0.9f,
                idleAnimationStyle = IdleAnimationStyle.BobTilt,
                seedIncome = 5,
                isLiving = true,
                dragonRejectMessage = "omg unbelieveable"
            });

            Register(new ItemDefinition { id = "chili_1", name = "Chili Seed", description = "A tiny seed full of spicy potential.", type = ItemType.Crop, level = 1, color = new Color(0.47f, 0.77f, 0.37f, 1f), shortLabel = "1", visualScale = 0.72f });
            Register(new ItemDefinition { id = "chili_2", name = "Chili Sprout", description = "A fresh sprout with two brave leaves.", type = ItemType.Crop, level = 2, color = new Color(0.38f, 0.72f, 0.31f, 1f), shortLabel = "2", visualScale = 0.82f });
            Register(new ItemDefinition { id = "chili_3", name = "Chibi Chili", description = "Small, cute and already hot-headed.", type = ItemType.Crop, level = 3, color = new Color(0.51f, 0.77f, 0.29f, 1f), shortLabel = "3", visualScale = 0.92f, alignToCellBottom = true, visualBottomInsetCells = 0.1f, seedIncome = 1, satiety = 10, damage = 5, isLiving = true });
            Register(new ItemDefinition { id = "chili_4", name = "Rookie Chili", description = "Learning how to stand proud on the farm.", type = ItemType.Crop, level = 4, color = new Color(0.75f, 0.79f, 0.31f, 1f), shortLabel = "4", visualScale = 0.98f, alignToCellBottom = true, visualBottomInsetCells = 0.1f, seedIncome = 2, satiety = 25, damage = 10, isLiving = true });
            Register(new ItemDefinition { id = "chili_5", name = "Farmer Chili", description = "Knows every furrow and harvest rhythm.", type = ItemType.Crop, level = 5, color = new Color(0.86f, 0.71f, 0.23f, 1f), shortLabel = "5", visualScale = 1.04f, alignToCellBottom = true, visualBottomInsetCells = 0.1f, seedIncome = 3, satiety = 60, damage = 25, isLiving = true });
            Register(new ItemDefinition { id = "chili_6", name = "Scout Chili", description = "Spots the juiciest merge opportunities.", type = ItemType.Crop, level = 6, color = new Color(0.9f, 0.57f, 0.2f, 1f), shortLabel = "6", visualScale = 1.28f, alignToCellBottom = true, visualBottomInsetCells = 0.1f, seedIncome = 5, satiety = 140, damage = 50, isLiving = true });
            Register(new ItemDefinition { id = "chili_7", name = "Fighter Chili", description = "A fierce pepper with a bold stance.", type = ItemType.Crop, level = 7, color = new Color(0.92f, 0.43f, 0.2f, 1f), shortLabel = "7", visualScale = 1.3f, alignToCellBottom = true, visualBottomInsetCells = 0.1f, seedIncome = 7, satiety = 300, damage = 100, isLiving = true });
            Register(new ItemDefinition { id = "chili_8", name = "Captain Chili", description = "Commands rows of crops with confidence.", type = ItemType.Crop, level = 8, color = new Color(0.92f, 0.3f, 0.2f, 1f), shortLabel = "8", visualScale = 1.32f, alignToCellBottom = true, visualBottomInsetCells = 0.1f, seedIncome = 10, satiety = 700, damage = 225, isLiving = true });
            Register(new ItemDefinition { id = "chili_9", name = "Chili Knight", description = "Legendary guardian of the spicy realm.", type = ItemType.Crop, level = 9, color = new Color(0.88f, 0.2f, 0.2f, 1f), shortLabel = "9", visualScale = 1.34f, alignToCellBottom = true, visualBottomInsetCells = 0.1f, seedIncome = 14, satiety = 1500, damage = 500, isLiving = true });

            _mergeNext["chili_1"] = "chili_2";
            _mergeNext["chili_2"] = "chili_3";
            _mergeNext["chili_3"] = "chili_4";
            _mergeNext["chili_4"] = "chili_5";
            _mergeNext["chili_5"] = "chili_6";
            _mergeNext["chili_6"] = "chili_7";
            _mergeNext["chili_7"] = "chili_8";
            _mergeNext["chili_8"] = "chili_9";

            Register(new ItemDefinition { id = "watermelon_1", name = "Watermelon Sprout", description = "A tiny watermelon sprout pushing through the soil.", type = ItemType.Crop, level = 1, color = new Color(0.49f, 0.82f, 0.38f, 1f), shortLabel = "W1", spriteResource = "watermelon_01", visualScale = 0.72f, satiety = 1 });
            Register(new ItemDefinition { id = "watermelon_2", name = "Watermelon Vine", description = "A young vine already carrying a promising little melon.", type = ItemType.Crop, level = 2, color = new Color(0.4f, 0.74f, 0.34f, 1f), shortLabel = "W2", spriteResource = "watermelon_02", visualScale = 0.82f, satiety = 2 });
            Register(new ItemDefinition { id = "watermelon_3", name = "Melon Bud", description = "A whole little melon waiting for its face and fighting spirit.", type = ItemType.Crop, level = 3, color = new Color(0.43f, 0.74f, 0.34f, 1f), shortLabel = "W3", spriteResource = "watermelon_03", visualScale = 0.92f, alignToCellBottom = true, visualBottomInsetCells = 0.05f, waterIncome = 1, satiety = 30, isLiving = true });
            Register(new ItemDefinition { id = "watermelon_4", name = "Watermelon Brawler", description = "A punchy recruit with juice to spare.", type = ItemType.Crop, level = 4, color = new Color(0.48f, 0.76f, 0.36f, 1f), shortLabel = "W4", spriteResource = "watermelon_04", visualScale = 0.96f, alignToCellBottom = true, visualBottomInsetCells = 0.05f, waterIncome = 2, satiety = 75, damage = 10, isLiving = true });
            Register(new ItemDefinition { id = "watermelon_5", name = "Watermelon Slinger", description = "Fights from range with a trusty sling.", type = ItemType.Crop, level = 5, color = new Color(0.52f, 0.77f, 0.36f, 1f), shortLabel = "W5", spriteResource = "watermelon_05", visualScale = 1f, alignToCellBottom = true, visualBottomInsetCells = 0.05f, waterIncome = 4, satiety = 175, damage = 18, isLiving = true });
            Register(new ItemDefinition { id = "watermelon_6", name = "Watermelon Guard", description = "A dependable bruiser with a shield.", type = ItemType.Crop, level = 6, color = new Color(0.55f, 0.78f, 0.37f, 1f), shortLabel = "W6", spriteResource = "watermelon_06", visualScale = 1.02f, alignToCellBottom = true, visualBottomInsetCells = 0.05f, waterIncome = 6, satiety = 400, damage = 35, isLiving = true });
            Register(new ItemDefinition { id = "watermelon_7", name = "Watermelon Swordsman", description = "Fast blade, thick rind, no fear.", type = ItemType.Crop, level = 7, color = new Color(0.58f, 0.79f, 0.38f, 1f), shortLabel = "W7", spriteResource = "watermelon_07", visualScale = 1.04f, alignToCellBottom = true, visualBottomInsetCells = 0.05f, waterIncome = 9, satiety = 1000, damage = 70, isLiving = true });
            Register(new ItemDefinition { id = "watermelon_8", name = "Watermelon Knight", description = "A heroic melon champion in shining rind.", type = ItemType.Crop, level = 8, color = new Color(0.62f, 0.82f, 0.4f, 1f), shortLabel = "W8", spriteResource = "watermelon_08", visualScale = 1.06f, alignToCellBottom = true, visualBottomInsetCells = 0.05f, waterIncome = 12, satiety = 2500, damage = 150, isLiving = true });

            Register(new ItemDefinition { id = "dragon_unlock", name = "Dragon", description = "The heart of the farm. This unlock reward is already active in the prototype.", type = ItemType.Support, level = 0, color = new Color(0.48f, 0.86f, 0.24f, 1f), shortLabel = "DRGN", visualScale = 1f });
            Register(new ItemDefinition { id = "hay_1", name = "Hay Bundle", description = "Used for new buildings and tools. Merge it into a larger stack or feed it to the dragon to cash out Hay.", type = ItemType.Support, level = 1, color = new Color(0.9f, 0.77f, 0.35f, 1f), shortLabel = "H1", visualScale = 0.82f, cashOutResource = ResourceKind.Straw, cashOutAmount = 2, evolutionLineId = "hay" });
            Register(new ItemDefinition { id = "hay_2", name = "Hay Stack", description = "Used for new buildings and tools. Feed it to the dragon to cash out Hay, or merge it into a bigger stack.", type = ItemType.Support, level = 2, color = new Color(0.94f, 0.78f, 0.29f, 1f), shortLabel = "H2", visualScale = 0.94f, cashOutResource = ResourceKind.Straw, cashOutAmount = 5, evolutionLineId = "hay" });
            Register(new ItemDefinition { id = "hay_3", name = "Big Hay Stack", description = "Used for new buildings and tools. Feed it to the dragon to cash out a rich Hay reward.", type = ItemType.Support, level = 3, color = new Color(0.97f, 0.82f, 0.26f, 1f), shortLabel = "H3", visualScale = 1.08f, cashOutResource = ResourceKind.Straw, cashOutAmount = 12, evolutionLineId = "hay" });
            Register(new ItemDefinition { id = "seed_barrel_1", name = "Seed Barrel", description = "Merge to improve efficiency or feed to the dragon.", type = ItemType.Support, level = 1, color = new Color(0.72f, 0.48f, 0.19f, 1f), shortLabel = "SB1", spriteResource = "seed_barrel_1", visualScale = 1f, restoreResource = ResourceKind.Seeds, restorePercentBps = EnergyRestoreLevel1PercentBps, evolutionLineId = "seed_barrel" });
            Register(new ItemDefinition { id = "seed_barrel_2", name = "Seed Barrel", description = "Merge to improve efficiency or feed to the dragon.", type = ItemType.Support, level = 2, color = new Color(0.75f, 0.5f, 0.2f, 1f), shortLabel = "SB2", spriteResource = "seed_barrel_2", visualScale = 1f, restoreResource = ResourceKind.Seeds, restorePercentBps = EnergyRestoreLevel2PercentBps, evolutionLineId = "seed_barrel" });
            Register(new ItemDefinition { id = "seed_barrel_3", name = "Seed Barrel", description = "Feed to the dragon to restore resources.", type = ItemType.Support, level = 3, color = new Color(0.78f, 0.53f, 0.21f, 1f), shortLabel = "SB3", spriteResource = "seed_barrel_3", visualScale = 1f, restoreResource = ResourceKind.Seeds, restorePercentBps = EnergyRestoreLevel3PercentBps, evolutionLineId = "seed_barrel" });
            Register(new ItemDefinition { id = "water_barrel_1", name = "Water Barrel", description = "Merge to improve efficiency or feed to the dragon.", type = ItemType.Support, level = 1, color = new Color(0.23f, 0.56f, 0.86f, 1f), shortLabel = "WB1", spriteResource = "water_barrel_1", visualScale = 1f, restoreResource = ResourceKind.Water, restorePercentBps = EnergyRestoreLevel1PercentBps, evolutionLineId = "water_barrel" });
            Register(new ItemDefinition { id = "water_barrel_2", name = "Water Barrel", description = "Merge to improve efficiency or feed to the dragon.", type = ItemType.Support, level = 2, color = new Color(0.2f, 0.52f, 0.83f, 1f), shortLabel = "WB2", spriteResource = "water_barrel_2", visualScale = 1f, restoreResource = ResourceKind.Water, restorePercentBps = EnergyRestoreLevel2PercentBps, evolutionLineId = "water_barrel" });
            Register(new ItemDefinition { id = "water_barrel_3", name = "Water Barrel", description = "Feed to the dragon to restore resources.", type = ItemType.Support, level = 3, color = new Color(0.18f, 0.48f, 0.8f, 1f), shortLabel = "WB3", spriteResource = "water_barrel_3", visualScale = 1f, restoreResource = ResourceKind.Water, restorePercentBps = EnergyRestoreLevel3PercentBps, evolutionLineId = "water_barrel" });
            Register(new ItemDefinition { id = "fertilizer_barrel_1", name = "Fertilizer Barrel", description = "Merge to improve efficiency or feed to the dragon.", type = ItemType.Support, level = 1, color = new Color(0.46f, 0.58f, 0.2f, 1f), shortLabel = "FB1", spriteResource = "fertilizer_barrel_1", visualScale = 1f, restoreResource = ResourceKind.Fertilizer, restorePercentBps = EnergyRestoreLevel1PercentBps, evolutionLineId = "fertilizer_barrel" });
            Register(new ItemDefinition { id = "fertilizer_barrel_2", name = "Fertilizer Barrel", description = "Merge to improve efficiency or feed to the dragon.", type = ItemType.Support, level = 2, color = new Color(0.42f, 0.55f, 0.19f, 1f), shortLabel = "FB2", spriteResource = "fertilizer_barrel_2", visualScale = 1f, restoreResource = ResourceKind.Fertilizer, restorePercentBps = EnergyRestoreLevel2PercentBps, evolutionLineId = "fertilizer_barrel" });
            Register(new ItemDefinition { id = "fertilizer_barrel_3", name = "Fertilizer Barrel", description = "Feed to the dragon to restore resources.", type = ItemType.Support, level = 3, color = new Color(0.39f, 0.51f, 0.18f, 1f), shortLabel = "FB3", spriteResource = "fertilizer_barrel_3", visualScale = 1f, restoreResource = ResourceKind.Fertilizer, restorePercentBps = EnergyRestoreLevel3PercentBps, evolutionLineId = "fertilizer_barrel" });
            Register(new ItemDefinition { id = "wood_1", name = "Wood Bundle", description = "Used for new buildings and tools. Merge it into a larger stack or feed it to the dragon to cash out Wood.", type = ItemType.Support, level = 1, color = new Color(0.68f, 0.43f, 0.22f, 1f), shortLabel = "WD1", visualScale = 0.82f, cashOutResource = ResourceKind.Wood, cashOutAmount = 2, evolutionLineId = "wood" });
            Register(new ItemDefinition { id = "wood_2", name = "Firewood Bundle", description = "Used for new buildings and tools. Feed it to the dragon to cash out Wood, or merge it into a bigger stack.", type = ItemType.Support, level = 2, color = new Color(0.64f, 0.4f, 0.22f, 1f), shortLabel = "WD2", visualScale = 0.94f, cashOutResource = ResourceKind.Wood, cashOutAmount = 5, evolutionLineId = "wood" });
            Register(new ItemDefinition { id = "wood_3", name = "Timber Stack", description = "Used for new buildings and tools. Feed it to the dragon to cash out a rich Wood reward.", type = ItemType.Support, level = 3, color = new Color(0.56f, 0.33f, 0.18f, 1f), shortLabel = "WD3", visualScale = 1.08f, cashOutResource = ResourceKind.Wood, cashOutAmount = 12, evolutionLineId = "wood" });
            Register(new ItemDefinition { id = "wood_crate_1", name = "Wood Crate", description = "A crate full of wood reward placeholders.", type = ItemType.Support, level = 1, color = new Color(0.47f, 0.29f, 0.16f, 1f), shortLabel = "WCR", visualScale = 1.02f });
            Register(new ItemDefinition { id = "hay_crate_1", name = "Hay Crate", description = "A crate of hay rewards. Functionality will be expanded later.", type = ItemType.Support, level = 1, color = new Color(0.81f, 0.68f, 0.25f, 1f), shortLabel = "HCR", visualScale = 1.02f });
            Register(new ItemDefinition { id = "barrel_truck_1", name = "Barrel Cart", description = "A larger quest reward placeholder for future utility systems.", type = ItemType.Support, level = 1, color = new Color(0.58f, 0.42f, 0.23f, 1f), shortLabel = "CART", visualScale = 1.08f });
            Register(new ItemDefinition { id = "onigiri_1", name = "Onigiri", description = "A tasty quest reward placeholder. Feed it to the dragon for now.", type = ItemType.Crop, level = 1, color = new Color(0.94f, 0.94f, 0.9f, 1f), shortLabel = "ONI", visualScale = 0.84f, satiety = 120 });
            Register(new ItemDefinition { id = "gems_2", name = "Gem Cluster", description = "Placeholder premium reward. Later this will be converted into hard currency.", type = ItemType.Support, level = 2, color = new Color(0.44f, 0.93f, 1f, 1f), shortLabel = "G2", visualScale = 0.94f });
            Register(new ItemDefinition { id = "barn_1", name = "Barn", description = "A storage building placeholder unlocked from quests. Higher levels are merged for now.", type = ItemType.Support, level = 1, color = new Color(0.69f, 0.41f, 0.24f, 1f), shortLabel = "B1", visualScale = 1.06f });
            Register(new ItemDefinition { id = "barn_2", name = "Barn", description = "A bigger barn placeholder. Real storage functionality will come later.", type = ItemType.Support, level = 2, color = new Color(0.75f, 0.46f, 0.26f, 1f), shortLabel = "B2", visualScale = 1.1f });
            Register(new ItemDefinition { id = "barn_3", name = "Barn", description = "The current top placeholder barn used by quests.", type = ItemType.Support, level = 3, color = new Color(0.82f, 0.52f, 0.28f, 1f), shortLabel = "B3", visualScale = 1.14f });
            Register(new ItemDefinition { id = "sapling_stand_1", name = "Sapling Stand", description = "A second placeholder generator that spends water and drops a new merge line.", type = ItemType.Generator, level = 1, spawnCost = 250, spawnCostResource = ResourceKind.Water, spawnItemId = "sapling_friend_1", color = new Color(0.42f, 0.68f, 0.36f, 1f), shortLabel = "SP1", visualScale = 1.1f });
            Register(new ItemDefinition { id = "sapling_stand_2", name = "Sapling Stand", description = "An upgraded sapling generator placeholder.", type = ItemType.Generator, level = 2, spawnCost = 325, spawnCostResource = ResourceKind.Water, spawnItemId = "sapling_friend_1", color = new Color(0.46f, 0.74f, 0.38f, 1f), shortLabel = "SP2", visualScale = 1.12f });
            Register(new ItemDefinition { id = "sapling_stand_3", name = "Sapling Stand", description = "A sturdy sapling generator placeholder for later content.", type = ItemType.Generator, level = 3, spawnCost = 425, spawnCostResource = ResourceKind.Water, spawnItemId = "sapling_friend_1", color = new Color(0.5f, 0.8f, 0.4f, 1f), shortLabel = "SP3", visualScale = 1.14f });
            Register(new ItemDefinition { id = "sapling_friend_1", name = "Garden Bud", description = "The first placeholder creature from the Sapling Stand.", type = ItemType.Crop, level = 1, color = new Color(0.44f, 0.8f, 0.46f, 1f), shortLabel = "G1", visualScale = 0.76f });
            Register(new ItemDefinition { id = "sapling_friend_2", name = "Twig Pal", description = "A small garden companion placeholder.", type = ItemType.Crop, level = 2, color = new Color(0.4f, 0.76f, 0.42f, 1f), shortLabel = "G2", visualScale = 0.84f });
            Register(new ItemDefinition { id = "sapling_friend_3", name = "Leafling", description = "A cheerful placeholder creature growing from the stand.", type = ItemType.Crop, level = 3, color = new Color(0.36f, 0.72f, 0.38f, 1f), shortLabel = "G3", visualScale = 0.92f, isLiving = true });
            Register(new ItemDefinition { id = "sapling_friend_4", name = "Bloom Buddy", description = "A mid-tier placeholder creature for the gardener line.", type = ItemType.Crop, level = 4, color = new Color(0.34f, 0.68f, 0.36f, 1f), shortLabel = "G4", visualScale = 1f, isLiving = true });
            Register(new ItemDefinition { id = "sapling_friend_5", name = "Garden Spirit", description = "A high-tier placeholder creature from the Sapling Stand.", type = ItemType.Crop, level = 5, color = new Color(0.3f, 0.62f, 0.34f, 1f), shortLabel = "G5", visualScale = 1.08f, isLiving = true });
            Register(new ItemDefinition { id = "roost_1", name = "Roost", description = "Placeholder unlock for future combat birds. The rooster system is not active yet.", type = ItemType.Support, level = 1, color = new Color(0.79f, 0.58f, 0.24f, 1f), shortLabel = "RST", visualScale = 1.12f });
            Register(new ItemDefinition { id = "silo_1", name = "Silo", description = "Placeholder unlock for future fertilizer storage. Functionality comes later.", type = ItemType.Support, level = 1, color = new Color(0.57f, 0.64f, 0.76f, 1f), shortLabel = "SILO", visualScale = 1.12f });

            _mergeNext["seed_table_1"] = "seed_table_2";
            _mergeNext["seed_table_2"] = "seed_table_3";
            _mergeNext["seed_table_3"] = "seed_table_4";
            _mergeNext["seed_table_4"] = "seed_table_5";
            _mergeNext["watermelon_1"] = "watermelon_2";
            _mergeNext["watermelon_2"] = "watermelon_3";
            _mergeNext["watermelon_3"] = "watermelon_4";
            _mergeNext["watermelon_4"] = "watermelon_5";
            _mergeNext["watermelon_5"] = "watermelon_6";
            _mergeNext["watermelon_6"] = "watermelon_7";
            _mergeNext["watermelon_7"] = "watermelon_8";
            _mergeNext["hay_1"] = "hay_2";
            _mergeNext["hay_2"] = "hay_3";
            _mergeNext["seed_barrel_1"] = "seed_barrel_2";
            _mergeNext["seed_barrel_2"] = "seed_barrel_3";
            _mergeNext["water_barrel_1"] = "water_barrel_2";
            _mergeNext["water_barrel_2"] = "water_barrel_3";
            _mergeNext["fertilizer_barrel_1"] = "fertilizer_barrel_2";
            _mergeNext["fertilizer_barrel_2"] = "fertilizer_barrel_3";
            _mergeNext["wood_1"] = "wood_2";
            _mergeNext["wood_2"] = "wood_3";
            _mergeNext["barn_1"] = "barn_2";
            _mergeNext["barn_2"] = "barn_3";
            _mergeNext["sapling_stand_1"] = "sapling_stand_2";
            _mergeNext["sapling_stand_2"] = "sapling_stand_3";
            _mergeNext["sapling_friend_1"] = "sapling_friend_2";
            _mergeNext["sapling_friend_2"] = "sapling_friend_3";
            _mergeNext["sapling_friend_3"] = "sapling_friend_4";
            _mergeNext["sapling_friend_4"] = "sapling_friend_5";
        }

        private void Register(ItemDefinition definition)
        {
            if (string.IsNullOrWhiteSpace(definition.spriteResource))
            {
                definition.spriteResource = definition.id;
            }

            if ((definition.spawnPoolIds == null || definition.spawnPoolIds.Length == 0) && !string.IsNullOrWhiteSpace(definition.spawnItemId))
            {
                definition.spawnPoolIds = new[] { definition.spawnItemId };
            }

            if (definition.spawnPoolIds != null && definition.spawnPoolIds.Length > 0)
            {
                if (definition.spawnPoolWeights == null || definition.spawnPoolWeights.Length != definition.spawnPoolIds.Length)
                {
                    definition.spawnPoolWeights = new int[definition.spawnPoolIds.Length];
                    for (int i = 0; i < definition.spawnPoolWeights.Length; i++)
                    {
                        definition.spawnPoolWeights[i] = 1;
                    }
                }
            }

            if (definition.visualScale <= 0f)
            {
                definition.visualScale = 1f;
            }

            if (definition.visualHeightScale <= 0f)
            {
                definition.visualHeightScale = 1f;
            }

            if (definition.idleMotionScale <= 0f)
            {
                definition.idleMotionScale = 1f;
            }

            _definitions[definition.id] = definition;
        }

        private void BuildQuestDefinitions()
        {
            _questTiers = new[]
            {
                new QuestTierDefinition
                {
                    tier = 1,
                    title = "Tier 1 Quests",
                    unlockRewardItemId = "dragon_unlock",
                    tasks = new[]
                    {
                        new QuestTaskDefinition { index = 1, title = "Get 5 Chili Seeds", objectiveType = QuestObjectiveType.GeneratedItemCount, targetId = "chili_1", targetCount = 5, rewardItemId = "hay_1" },
                        new QuestTaskDefinition { index = 2, title = "Create a Chili Pepper", objectiveType = QuestObjectiveType.ReachItemLevel, targetId = "chili_3", targetCount = 3, rewardItemId = "hay_1" },
                        new QuestTaskDefinition { index = 3, title = "Make a Big Hay Stack", objectiveType = QuestObjectiveType.ReachItemLevel, targetId = "hay_2", targetCount = 2, rewardItemId = "hay_2" },
                        new QuestTaskDefinition { index = 4, title = "Tap Anna 10 Times", objectiveType = QuestObjectiveType.AnnaTapCount, targetCount = 10, rewardItemId = "hay_2" }
                    }
                },
                new QuestTierDefinition
                {
                    tier = 2,
                    title = "Tier 2 Quests",
                    unlockRewardItemId = "seed_table_1",
                    tasks = new[]
                    {
                        new QuestTaskDefinition { index = 1, title = "Feed the Dragon a Seed", objectiveType = QuestObjectiveType.FeedItemCount, targetId = "chili_1", targetCount = 1, rewardItemId = "seed_barrel_1", note = "Seed Barrels restore Seeds when fed to the dragon." },
                        new QuestTaskDefinition { index = 2, title = "Feed the Dragon Hay", objectiveType = QuestObjectiveType.FeedItemCount, targetId = "hay", targetCount = 1, rewardItemId = "seed_barrel_1" },
                        new QuestTaskDefinition { index = 3, title = "Own a Level 3+ Chili", objectiveType = QuestObjectiveType.ReachItemLevel, targetId = "chili_3", targetCount = 3, rewardItemId = "hay_2" },
                        new QuestTaskDefinition { index = 4, title = "Reach Dragon Level 2", objectiveType = QuestObjectiveType.ReachDragonLevel, targetCount = 2, rewardItemId = "hay_3" }
                    }
                },
                new QuestTierDefinition
                {
                    tier = 3,
                    title = "Tier 3 Quests",
                    unlockRewardItemId = "barn_1",
                    tasks = new[]
                    {
                        new QuestTaskDefinition { index = 1, title = "Merge Things 50 Times", objectiveType = QuestObjectiveType.MergeCount, targetCount = 50, rewardItemId = "hay_3" },
                        new QuestTaskDefinition { index = 2, title = "Own a Level 2+ Seed Table", objectiveType = QuestObjectiveType.ReachItemLevel, targetId = "seed_table_2", targetCount = 2, rewardItemId = "seed_barrel_2" },
                        new QuestTaskDefinition { index = 3, title = "Own a Level 4+ Chili", objectiveType = QuestObjectiveType.ReachItemLevel, targetId = "chili_4", targetCount = 4, rewardItemId = "wood_2" },
                        new QuestTaskDefinition { index = 4, title = "Reach Dragon Level 5", objectiveType = QuestObjectiveType.ReachDragonLevel, targetCount = 5, rewardItemId = "hay_3" }
                    }
                },
                new QuestTierDefinition
                {
                    tier = 4,
                    title = "Tier 4 Quests",
                    unlockRewardItemId = "sapling_stand_1",
                    tasks = new[]
                    {
                        new QuestTaskDefinition { index = 1, title = "Build a Barn", objectiveType = QuestObjectiveType.BuildCount, targetId = "barn_1", targetCount = 1, rewardItemId = "hay_3", note = "This unlocks the second generator path that spends water." },
                        new QuestTaskDefinition { index = 2, title = "Open a Chest", objectiveType = QuestObjectiveType.OpenChestCount, targetCount = 1, rewardItemId = "wood_3" },
                        new QuestTaskDefinition { index = 3, title = "Own a Level 3+ Seed Table", objectiveType = QuestObjectiveType.ReachItemLevel, targetId = "seed_table_3", targetCount = 3, rewardItemId = "seed_barrel_3" },
                        new QuestTaskDefinition { index = 4, title = "Own a Level 3+ Watermelon", objectiveType = QuestObjectiveType.ReachItemLevel, targetId = "watermelon_3", targetCount = 3, rewardItemId = "wood_crate_1" }
                    }
                },
                new QuestTierDefinition
                {
                    tier = 5,
                    title = "Tier 5 Quests",
                    unlockRewardItemId = "roost_1",
                    tasks = new[]
                    {
                        new QuestTaskDefinition { index = 1, title = "Build a Sapling Stand", objectiveType = QuestObjectiveType.BuildCount, targetId = "sapling_stand_1", targetCount = 1, rewardItemId = "barrel_truck_1", note = "Roosts and combat birds are still placeholder content in this prototype." },
                        new QuestTaskDefinition { index = 2, title = "Defeat a Crow Twice", objectiveType = QuestObjectiveType.DefeatCrowCount, targetCount = 2, rewardItemId = "hay_crate_1" },
                        new QuestTaskDefinition { index = 3, title = "Merge Things 250 Times", objectiveType = QuestObjectiveType.MergeCount, targetCount = 250, rewardItemId = "wood_3" },
                        new QuestTaskDefinition { index = 4, title = "Own a Level 5+ Garden Creature", objectiveType = QuestObjectiveType.ReachItemLevel, targetId = "sapling_friend_5", targetCount = 5, rewardItemId = "onigiri_1", note = "Onigiri is a placeholder dragon food reward for now." }
                    }
                },
                new QuestTierDefinition
                {
                    tier = 6,
                    title = "Tier 6 Quests",
                    unlockRewardItemId = "silo_1",
                    tasks = new[]
                    {
                        new QuestTaskDefinition { index = 1, title = "Reach Dragon Level 10", objectiveType = QuestObjectiveType.ReachDragonLevel, targetCount = 10, rewardItemId = "wood_crate_1" },
                        new QuestTaskDefinition { index = 2, title = "Own a Level 3+ Barn", objectiveType = QuestObjectiveType.ReachItemLevel, targetId = "barn_3", targetCount = 3, rewardItemId = "seed_barrel_3" },
                        new QuestTaskDefinition { index = 3, title = "Open 5 Chests", objectiveType = QuestObjectiveType.OpenChestCount, targetCount = 5, rewardItemId = "gems_2", note = "Gem rewards are placeholder hard-currency objects for a later pass." },
                        new QuestTaskDefinition { index = 4, title = "Own a Level 3+ Battle Rooster", objectiveType = QuestObjectiveType.ReachItemLevel, targetId = "rooster_3", targetCount = 3, rewardItemId = "wood_2" }
                    }
                }
            };
        }

        private void ResetQuestProgress()
        {
            _claimedQuestTaskKeys.Clear();
            _claimedQuestTierRewards.Clear();
            _unlockedBuildOfferIds.Clear();
            _questGeneratedChiliSeedCount = 0;
            _questMergeCount = 0;
            _questAnnaTapCount = 0;
            _questFeedSeedCount = 0;
            _questFeedHayCount = 0;
            _questChestOpenCount = 0;
            _questCrowDefeatCount = 0;
            _questBuiltBarnCount = 0;
            _questBuiltSaplingStandCount = 0;
            _questHighestHayLevel = 0;
            _questHighestChiliLevel = 0;
            _questHighestWatermelonLevel = 0;
            _questHighestSeedTableLevel = 0;
            _questHighestBarnLevel = 0;
            _questHighestSaplingStandLevel = 0;
            _questHighestSaplingFriendLevel = 0;
            _questHighestRoosterLevel = 0;
        }

        private static string GetQuestTaskKey(int tier, int taskIndex)
        {
            return $"{tier}:{taskIndex}";
        }

        private bool IsQuestTaskClaimed(QuestTaskDefinition task, int tier)
        {
            return task != null && _claimedQuestTaskKeys.Contains(GetQuestTaskKey(tier, task.index));
        }

        private bool IsQuestTierRewardClaimed(int tier)
        {
            return _claimedQuestTierRewards.Contains(tier);
        }

        private void ClaimQuestTaskReward(QuestTierDefinition tierDefinition, QuestTaskDefinition task)
        {
            if (tierDefinition == null || task == null || IsQuestTaskClaimed(task, tierDefinition.tier) || !IsQuestTaskComplete(task))
            {
                return;
            }

            _claimedQuestTaskKeys.Add(GetQuestTaskKey(tierDefinition.tier, task.index));
            QueueMailRewardInternal(task.rewardItemId);

            if (TryAutoCompleteQuestTier(tierDefinition, true))
            {
                return;
            }

            ShowFeedback("Reward sent to Mail", new Color(0.82f, 1f, 0.74f, 1f));
            RefreshBottomUi();
            RefreshHud();
            SaveState();
        }

        private void ClaimQuestTierReward(QuestTierDefinition tierDefinition)
        {
            TryAutoCompleteQuestTier(tierDefinition, true);
        }

        private bool TryAutoCompleteCurrentQuestTier(bool animateTransition)
        {
            QuestTierDefinition currentTier = GetCurrentQuestTier(out bool allQuestTiersCompleted);
            if (currentTier == null || allQuestTiersCompleted)
            {
                return false;
            }

            return TryAutoCompleteQuestTier(currentTier, animateTransition);
        }

        private bool TryAutoCompleteQuestTier(QuestTierDefinition tierDefinition, bool animateTransition)
        {
            if (tierDefinition == null || IsQuestTierRewardClaimed(tierDefinition.tier) || !AreAllQuestTaskRewardsClaimed(tierDefinition))
            {
                return false;
            }

            _claimedQuestTierRewards.Add(tierDefinition.tier);
            ApplyQuestTierUnlock(tierDefinition.unlockRewardItemId);
            ShowFeedback("Completed!", new Color(1f, 0.94f, 0.66f, 1f));

            bool animateQuestScreen = animateTransition && IsQuestScreenVisible();
            if (animateQuestScreen)
            {
                if (_questTierTransitionRoutine != null)
                {
                    StopCoroutine(_questTierTransitionRoutine);
                    _questTierTransitionRoutine = null;
                }

                _questTierTransitionRoutine = StartCoroutine(AnimateQuestTierTransition());
            }
            else
            {
                RefreshHud();
            }

            SaveState();
            return true;
        }

        private void ApplyQuestTierUnlock(string unlockRewardItemId)
        {
            switch (unlockRewardItemId)
            {
                case "seed_table_1":
                case "barn_1":
                case "sapling_stand_1":
                case "roost_1":
                case "silo_1":
                    _unlockedBuildOfferIds.Add(unlockRewardItemId);
                    break;
            }
        }

        private bool IsBuildOfferUnlocked(string itemId)
        {
            if (string.IsNullOrWhiteSpace(itemId))
            {
                return false;
            }

            return _unlockedBuildOfferIds.Contains(itemId);
        }

        private void OnQuestGeneratedItem(string itemId)
        {
            if (string.Equals(itemId, "chili_1", StringComparison.Ordinal))
            {
                _questGeneratedChiliSeedCount++;
            }
        }

        private void OnQuestItemFed(ItemDefinition definition)
        {
            if (definition == null)
            {
                return;
            }

            if (string.Equals(definition.id, "chili_1", StringComparison.Ordinal))
            {
                _questFeedSeedCount++;
            }

            if (definition.id.StartsWith("hay_", StringComparison.Ordinal))
            {
                _questFeedHayCount++;
            }
        }

        private void OnQuestAnnaTapped(ItemInstance item)
        {
            if (item != null && item.definition != null && string.Equals(item.definition.id, "farm_girl", StringComparison.Ordinal))
            {
                _questAnnaTapCount++;
            }
        }

        private void OnQuestMergeCompleted()
        {
            _questMergeCount++;
        }

        private void OnQuestBuildPurchased(string itemId)
        {
            if (string.Equals(itemId, "barn_1", StringComparison.Ordinal))
            {
                _questBuiltBarnCount++;
            }
            else if (string.Equals(itemId, "sapling_stand_1", StringComparison.Ordinal))
            {
                _questBuiltSaplingStandCount++;
            }
        }

        private void UpdateQuestMilestonesForItemDefinition(ItemDefinition definition)
        {
            if (definition == null)
            {
                return;
            }

            if (!TrySplitLevelledItemId(definition.id, out string rootId, out int level))
            {
                return;
            }

            switch (rootId)
            {
                case "hay":
                    _questHighestHayLevel = Mathf.Max(_questHighestHayLevel, level);
                    break;
                case "chili":
                    _questHighestChiliLevel = Mathf.Max(_questHighestChiliLevel, level);
                    break;
                case "watermelon":
                    _questHighestWatermelonLevel = Mathf.Max(_questHighestWatermelonLevel, level);
                    break;
                case "seed_table":
                    _questHighestSeedTableLevel = Mathf.Max(_questHighestSeedTableLevel, level);
                    break;
                case "barn":
                    _questHighestBarnLevel = Mathf.Max(_questHighestBarnLevel, level);
                    break;
                case "sapling_stand":
                    _questHighestSaplingStandLevel = Mathf.Max(_questHighestSaplingStandLevel, level);
                    break;
                case "sapling_friend":
                    _questHighestSaplingFriendLevel = Mathf.Max(_questHighestSaplingFriendLevel, level);
                    break;
                case "rooster":
                    _questHighestRoosterLevel = Mathf.Max(_questHighestRoosterLevel, level);
                    break;
            }
        }

        private static bool TrySplitLevelledItemId(string id, out string rootId, out int level)
        {
            rootId = null;
            level = 0;
            if (string.IsNullOrWhiteSpace(id))
            {
                return false;
            }

            int lastUnderscore = id.LastIndexOf('_');
            if (lastUnderscore <= 0 || lastUnderscore >= id.Length - 1)
            {
                return false;
            }

            rootId = id.Substring(0, lastUnderscore);
            string suffix = id.Substring(lastUnderscore + 1);
            return int.TryParse(suffix, NumberStyles.Integer, CultureInfo.InvariantCulture, out level);
        }

        private int GetHighestQuestLevelForRoot(string rootId)
        {
            switch (rootId)
            {
                case "hay":
                    return _questHighestHayLevel;
                case "chili":
                    return _questHighestChiliLevel;
                case "watermelon":
                    return _questHighestWatermelonLevel;
                case "seed_table":
                    return _questHighestSeedTableLevel;
                case "barn":
                    return _questHighestBarnLevel;
                case "sapling_stand":
                    return _questHighestSaplingStandLevel;
                case "sapling_friend":
                    return _questHighestSaplingFriendLevel;
                case "rooster":
                    return _questHighestRoosterLevel;
                default:
                    return 0;
            }
        }

        private int GetQuestTaskProgress(QuestTaskDefinition task)
        {
            if (task == null)
            {
                return 0;
            }

            switch (task.objectiveType)
            {
                case QuestObjectiveType.GeneratedItemCount:
                    return string.Equals(task.targetId, "chili_1", StringComparison.Ordinal) ? _questGeneratedChiliSeedCount : 0;
                case QuestObjectiveType.ReachItemLevel:
                    if (!TrySplitLevelledItemId(task.targetId, out string rootId, out int requiredLevel))
                    {
                        return 0;
                    }

                    return Mathf.Min(requiredLevel, GetHighestQuestLevelForRoot(rootId));
                case QuestObjectiveType.MergeCount:
                    return _questMergeCount;
                case QuestObjectiveType.AnnaTapCount:
                    return _questAnnaTapCount;
                case QuestObjectiveType.FeedItemCount:
                    if (string.Equals(task.targetId, "chili_1", StringComparison.Ordinal))
                    {
                        return _questFeedSeedCount;
                    }

                    if (string.Equals(task.targetId, "hay", StringComparison.Ordinal))
                    {
                        return _questFeedHayCount;
                    }

                    return 0;
                case QuestObjectiveType.ReachDragonLevel:
                    return _dragonLevel;
                case QuestObjectiveType.BuildCount:
                    if (string.Equals(task.targetId, "barn_1", StringComparison.Ordinal))
                    {
                        return _questBuiltBarnCount;
                    }

                    if (string.Equals(task.targetId, "sapling_stand_1", StringComparison.Ordinal))
                    {
                        return _questBuiltSaplingStandCount;
                    }

                    return 0;
                case QuestObjectiveType.OpenChestCount:
                    return _questChestOpenCount;
                case QuestObjectiveType.DefeatCrowCount:
                    return _questCrowDefeatCount;
                default:
                    return 0;
            }
        }

        private bool IsQuestTaskComplete(QuestTaskDefinition task)
        {
            return task != null && GetQuestTaskProgress(task) >= Mathf.Max(1, task.targetCount);
        }

        private bool IsQuestTierCompleted(QuestTierDefinition tierDefinition)
        {
            if (tierDefinition == null || tierDefinition.tasks == null)
            {
                return false;
            }

            for (int i = 0; i < tierDefinition.tasks.Length; i++)
            {
                if (!IsQuestTaskComplete(tierDefinition.tasks[i]))
                {
                    return false;
                }
            }

            return true;
        }

        private int GetQuestCompletedTaskCount(QuestTierDefinition tierDefinition)
        {
            if (tierDefinition == null || tierDefinition.tasks == null)
            {
                return 0;
            }

            int completed = 0;
            for (int i = 0; i < tierDefinition.tasks.Length; i++)
            {
                if (IsQuestTaskComplete(tierDefinition.tasks[i]))
                {
                    completed++;
                }
            }

            return completed;
        }

        private int GetQuestClaimedTaskRewardCount(QuestTierDefinition tierDefinition)
        {
            if (tierDefinition == null || tierDefinition.tasks == null)
            {
                return 0;
            }

            int claimed = 0;
            for (int i = 0; i < tierDefinition.tasks.Length; i++)
            {
                if (IsQuestTaskClaimed(tierDefinition.tasks[i], tierDefinition.tier))
                {
                    claimed++;
                }
            }

            return claimed;
        }

        private bool AreAllQuestTaskRewardsClaimed(QuestTierDefinition tierDefinition)
        {
            if (tierDefinition == null || tierDefinition.tasks == null || tierDefinition.tasks.Length == 0)
            {
                return false;
            }

            for (int i = 0; i < tierDefinition.tasks.Length; i++)
            {
                if (!IsQuestTaskClaimed(tierDefinition.tasks[i], tierDefinition.tier))
                {
                    return false;
                }
            }

            return true;
        }

        private QuestTierDefinition GetCurrentQuestTier(out bool allQuestTiersCompleted)
        {
            allQuestTiersCompleted = true;
            if (_questTiers == null || _questTiers.Length == 0)
            {
                return null;
            }

            QuestTierDefinition lastTier = _questTiers[_questTiers.Length - 1];
            for (int i = 0; i < _questTiers.Length; i++)
            {
                if (!_claimedQuestTierRewards.Contains(_questTiers[i].tier))
                {
                    allQuestTiersCompleted = false;
                    return _questTiers[i];
                }

                lastTier = _questTiers[i];
            }

            return lastTier;
        }

        private string GetQuestUnlockTitle(QuestTierDefinition tierDefinition)
        {
            if (tierDefinition == null || string.IsNullOrWhiteSpace(tierDefinition.unlockRewardItemId))
            {
                return "Quest Reward";
            }

            if (_definitions.TryGetValue(tierDefinition.unlockRewardItemId, out ItemDefinition definition))
            {
                return definition.name;
            }

            return tierDefinition.unlockRewardItemId;
        }

        private void StartNewGame()
        {
            _suppressAutoSave = true;
            ClearBoard();
            _seeds = startingSeeds;
            _water = startingWater;
            _fertilizer = startingFertilizer;
            _straw = startingStraw;
            _wood = startingWood;
            _stone = startingStone;
            _steel = startingSteel;
            _glass = startingGlass;
            _mailQueue.Clear();
            ResetQuestProgress();
            _dragonLevel = 1;
            _dragonXp = 0;
            _seedTickTimer = 0f;
            _openBottomTab = BottomMenuTab.None;
            ClampResourcesToCaps();
            TryApplyBoardSizeForDragonLevel(true);
            RefreshDragonProgress(true);

            EnsureMinimumGenerators(2);
            EnsureFarmGirlPresent();
            SelectItem(FindFirstGenerator() ?? FindFirstItem());
            _lastSavedUnixSeconds = GetCurrentUnixTimeSeconds();
            _suppressAutoSave = false;
            SaveState();
        }

        private bool TryRestoreSave(SaveData save)
        {
            if (save == null || save.items == null || save.items.Count == 0)
            {
                return false;
            }

            _suppressAutoSave = true;
            ClearBoard();
            ResetQuestProgress();
            _seeds = Mathf.Max(0, save.seeds);
            if (save.version >= 2)
            {
                _water = Mathf.Max(0, save.water);
                _fertilizer = Mathf.Max(0, save.fertilizer);
            }
            else
            {
                _water = startingWater;
                _fertilizer = startingFertilizer;
            }

            if (save.version >= 8)
            {
                _straw = Mathf.Max(0, save.straw);
                _wood = Mathf.Max(0, save.wood);
                _stone = Mathf.Max(0, save.stone);
                _steel = Mathf.Max(0, save.version >= 9 ? save.steel : save.metal);
                _glass = Mathf.Max(0, save.version >= 9 ? save.glass : save.plastic);
                _mailQueue.Clear();
                if (save.mailEntries != null)
                {
                    for (int i = 0; i < save.mailEntries.Count; i++)
                    {
                        MailEntrySaveData mailEntry = save.mailEntries[i];
                        if (mailEntry == null || string.IsNullOrWhiteSpace(mailEntry.itemId) || !_definitions.ContainsKey(mailEntry.itemId))
                        {
                            continue;
                        }

                        _mailQueue.Add(new MailEntry
                        {
                            itemId = mailEntry.itemId,
                            receivedAtUnixSeconds = mailEntry.receivedAtUnixSeconds
                        });
                    }
                }
            }
            else
            {
                _straw = startingStraw;
                _wood = startingWood;
                _stone = startingStone;
                _steel = startingSteel;
                _glass = startingGlass;
                _mailQueue.Clear();
            }

            if (save.version >= 10)
            {
                _questGeneratedChiliSeedCount = Mathf.Max(0, save.questGeneratedChiliSeedCount);
                _questMergeCount = Mathf.Max(0, save.questMergeCount);
                _questAnnaTapCount = Mathf.Max(0, save.questAnnaTapCount);
                _questFeedSeedCount = Mathf.Max(0, save.questFeedSeedCount);
                _questFeedHayCount = Mathf.Max(0, save.questFeedHayCount);
                _questChestOpenCount = Mathf.Max(0, save.questChestOpenCount);
                _questCrowDefeatCount = Mathf.Max(0, save.questCrowDefeatCount);
                _questBuiltBarnCount = Mathf.Max(0, save.questBuiltBarnCount);
                _questBuiltSaplingStandCount = Mathf.Max(0, save.questBuiltSaplingStandCount);
                _questHighestHayLevel = Mathf.Max(0, save.questHighestHayLevel);
                _questHighestChiliLevel = Mathf.Max(0, save.questHighestChiliLevel);
                _questHighestWatermelonLevel = Mathf.Max(0, save.questHighestWatermelonLevel);
                _questHighestSeedTableLevel = Mathf.Max(0, save.questHighestSeedTableLevel);
                _questHighestBarnLevel = Mathf.Max(0, save.questHighestBarnLevel);
                _questHighestSaplingStandLevel = Mathf.Max(0, save.questHighestSaplingStandLevel);
                _questHighestSaplingFriendLevel = Mathf.Max(0, save.questHighestSaplingFriendLevel);
                _questHighestRoosterLevel = Mathf.Max(0, save.questHighestRoosterLevel);

                if (save.claimedQuestTaskKeys != null)
                {
                    for (int i = 0; i < save.claimedQuestTaskKeys.Count; i++)
                    {
                        if (!string.IsNullOrWhiteSpace(save.claimedQuestTaskKeys[i]))
                        {
                            _claimedQuestTaskKeys.Add(save.claimedQuestTaskKeys[i]);
                        }
                    }
                }

                if (save.claimedQuestTiers != null)
                {
                    for (int i = 0; i < save.claimedQuestTiers.Count; i++)
                    {
                        _claimedQuestTierRewards.Add(save.claimedQuestTiers[i]);
                    }
                }

                if (save.unlockedBuildOfferIds != null)
                {
                    for (int i = 0; i < save.unlockedBuildOfferIds.Count; i++)
                    {
                        if (!string.IsNullOrWhiteSpace(save.unlockedBuildOfferIds[i]))
                        {
                            _unlockedBuildOfferIds.Add(save.unlockedBuildOfferIds[i]);
                        }
                    }
                }
            }
            else
            {
                _unlockedBuildOfferIds.Add("seed_table_1");
            }

            if (_questTiers != null)
            {
                for (int i = 0; i < _questTiers.Length; i++)
                {
                    QuestTierDefinition tierDefinition = _questTiers[i];
                    if (tierDefinition != null && _claimedQuestTierRewards.Contains(tierDefinition.tier))
                    {
                        ApplyQuestTierUnlock(tierDefinition.unlockRewardItemId);
                    }
                }
            }

            if (save.version >= 3)
            {
                _dragonLevel = Mathf.Max(1, save.dragonLevel);
                _dragonXp = Mathf.Max(0, save.dragonXp);
            }
            else
            {
                _dragonLevel = 1;
                _dragonXp = 0;
            }

            _seedTickTimer = save.version >= 4
                ? Mathf.Clamp(save.seedTickTimer, 0f, ChiliSeedTickInterval)
                : 0f;
            _openBottomTab = BottomMenuTab.None;
            ClampResourcesToCaps();

            NormalizeDragonProgress();
            Vector2Int levelBoardSize = GetBoardSizeForDragonLevel(_dragonLevel);
            bool canShrinkLegacySave = CountRestorableItems(save) <= (levelBoardSize.x * levelBoardSize.y);
            TryApplyBoardSizeForDragonLevel(save.version < 6 && canShrinkLegacySave);
            RefreshDragonProgress(true);

            List<string> deferredItemIds = new List<string>();
            for (int i = 0; i < save.items.Count; i++)
            {
                ItemSaveData data = save.items[i];
                if (data == null || string.IsNullOrEmpty(data.id))
                {
                    continue;
                }

                if (!_definitions.ContainsKey(data.id))
                {
                    continue;
                }

                Vector2Int cell = new Vector2Int(data.x, data.y);
                if (IsCellValid(cell) && GetItem(cell) == null)
                {
                    CreateItem(data.id, cell, false);
                }
                else
                {
                    deferredItemIds.Add(data.id);
                }
            }

            for (int i = 0; i < deferredItemIds.Count; i++)
            {
                Vector2Int fallbackCell = FindFirstEmptyCell();
                if (fallbackCell.x < 0)
                {
                    break;
                }

                CreateItem(deferredItemIds[i], fallbackCell, false);
            }

            if (!HasGenerator())
            {
                Vector2Int fallback = FindFirstEmptyCell();
                if (fallback.x >= 0)
                {
                    CreateItem("seed_table_1", fallback, false);
                }
            }

            if (save.version < 5)
            {
                _seeds = Mathf.Max(_seeds, startingSeeds);
                EnsureMinimumGenerators(2);
            }

            EnsureFarmGirlPresent();

            ItemInstance selectedFromSave = null;
            Vector2Int selectedCell = new Vector2Int(save.selectedX, save.selectedY);
            if (IsCellValid(selectedCell))
            {
                selectedFromSave = GetItem(selectedCell);
            }

            SelectItem(selectedFromSave ?? FindFirstItem());
            _lastSavedUnixSeconds = save.version >= 7 ? save.lastSavedUnixSeconds : 0L;
            ApplyOfflineProductionSinceLastSave();
            _suppressAutoSave = false;
            SaveState();
            return true;
        }

        private bool HasGenerator()
        {
            for (int y = 0; y < rows; y++)
            {
                for (int x = 0; x < columns; x++)
                {
                    ItemInstance item = _grid[x, y];
                    if (item != null && item.definition.type == ItemType.Generator)
                    {
                        return true;
                    }
                }
            }

            return false;
        }

        private ItemInstance FindFirstGenerator()
        {
            for (int y = 0; y < rows; y++)
            {
                for (int x = 0; x < columns; x++)
                {
                    ItemInstance item = _grid[x, y];
                    if (item != null && item.definition.type == ItemType.Generator)
                    {
                        return item;
                    }
                }
            }

            return null;
        }

        private int CountGenerators()
        {
            int count = 0;
            for (int y = 0; y < rows; y++)
            {
                for (int x = 0; x < columns; x++)
                {
                    ItemInstance item = _grid[x, y];
                    if (item != null && item.definition.type == ItemType.Generator)
                    {
                        count++;
                    }
                }
            }

            return count;
        }

        private void EnsureMinimumGenerators(int minimumCount)
        {
            int count = CountGenerators();
            Vector2Int[] preferredCells = GetDefaultGeneratorCells();
            for (int i = 0; i < preferredCells.Length && count < minimumCount; i++)
            {
                Vector2Int cell = preferredCells[i];
                if (!IsCellValid(cell) || GetItem(cell) != null)
                {
                    continue;
                }

                if (CreateItem("seed_table_1", cell, false) != null)
                {
                    count++;
                }
            }

            while (count < minimumCount)
            {
                Vector2Int fallback = FindFirstEmptyCell();
                if (fallback.x < 0)
                {
                    break;
                }

                if (CreateItem("seed_table_1", fallback, false) != null)
                {
                    count++;
                }
                else
                {
                    break;
                }
            }
        }

        private Vector2Int[] GetDefaultGeneratorCells()
        {
            int x = Mathf.Clamp(columns - 1, 0, columns - 1);
            int yTop = Mathf.Clamp(rows / 2, 0, rows - 1);
            int yBottom = Mathf.Clamp(yTop - 1, 0, rows - 1);
            return new[]
            {
                new Vector2Int(x, yTop),
                new Vector2Int(x, yBottom)
            };
        }

        private void EnsureFarmGirlPresent()
        {
            if (HasItemWithDefinition("farm_girl"))
            {
                return;
            }

            Vector2Int[] preferredCells = GetFarmGirlPreferredCells();
            for (int i = 0; i < preferredCells.Length; i++)
            {
                Vector2Int cell = preferredCells[i];
                if (!IsCellValid(cell) || GetItem(cell) != null)
                {
                    continue;
                }

                if (CreateItem("farm_girl", cell, false) != null)
                {
                    return;
                }
            }

            Vector2Int fallback = FindFirstEmptyCell();
            if (fallback.x >= 0)
            {
                CreateItem("farm_girl", fallback, false);
            }
        }

        private Vector2Int[] GetFarmGirlPreferredCells()
        {
            Vector2Int[] generatorCells = GetDefaultGeneratorCells();
            List<Vector2Int> candidates = new List<Vector2Int>(6);
            for (int i = 0; i < generatorCells.Length; i++)
            {
                Vector2Int cell = generatorCells[i];
                candidates.Add(new Vector2Int(cell.x - 1, cell.y));
                candidates.Add(new Vector2Int(cell.x - 1, cell.y + 1));
                candidates.Add(new Vector2Int(cell.x - 1, cell.y - 1));
            }

            return candidates.ToArray();
        }

        private bool HasItemWithDefinition(string definitionId)
        {
            for (int i = 0; i < _items.Count; i++)
            {
                ItemInstance item = _items[i];
                if (item != null && item.definition != null && string.Equals(item.definition.id, definitionId, StringComparison.Ordinal))
                {
                    return true;
                }
            }

            return false;
        }

        private void PollPointer(out bool down, out bool held, out bool up, out Vector2 screenPos)
        {
            bool pressed = false;
            Vector2 pos = _lastPointerScreenPos;

            if (Touchscreen.current != null)
            {
                TouchControl touch = Touchscreen.current.primaryTouch;
                UnityEngine.InputSystem.TouchPhase phase = touch.phase.ReadValue();
                pos = touch.position.ReadValue();
                if (touch.press.isPressed)
                {
                    pressed = true;
                }
                else if (_pointerWasPressed && (phase == UnityEngine.InputSystem.TouchPhase.Ended || phase == UnityEngine.InputSystem.TouchPhase.Canceled))
                {
                    pressed = false;
                }
            }

            if (!pressed && Mouse.current != null)
            {
                pos = Mouse.current.position.ReadValue();
                pressed = Mouse.current.leftButton.isPressed;
            }

            down = pressed && !_pointerWasPressed;
            up = !pressed && _pointerWasPressed;
            held = pressed;

            if (down || held || up)
            {
                _lastPointerScreenPos = pos;
            }

            screenPos = pos;
            _pointerWasPressed = pressed;
        }

        private void OnPointerDown(Vector2 screenPos)
        {
            _pointerDownScreenPos = screenPos;
            _pointerDownItem = TryGetItemAtScreen(screenPos);
            _dragItem = null;
            _isDragging = false;
            RefreshDragonFeedPreview();

            if (_pointerDownItem != null)
            {
                SelectItem(_pointerDownItem);
            }
            else
            {
                SelectItem(null);
            }
        }

        private void OnPointerHeld(Vector2 screenPos)
        {
            if (_pointerDownItem == null)
            {
                return;
            }

            if (!_isDragging)
            {
                float distance = Vector2.Distance(screenPos, _pointerDownScreenPos);
                if (distance < GetDragStartThresholdPixels(_pointerDownItem))
                {
                    return;
                }

                _isDragging = true;
                _dragItem = _pointerDownItem;
                _dragStartCell = _dragItem.cell;
                SetDraggedSorting(_dragItem);

                RefreshDragonFeedPreview();
            }

            Vector3 world = ScreenToWorld(screenPos);
            _dragItem.transform.position = new Vector3(world.x, world.y, 0f);
            _dragItem.transform.localScale = _dragItem.baseScale * 1.03f;
        }

        private void OnPointerUp(Vector2 screenPos)
        {
            if (_isDragging && _dragItem != null)
            {
                ResolveDrop(_dragItem, screenPos);
            }
            else
            {
                ItemInstance tapped = GetPointerUpTapTarget(screenPos);
                OnQuestAnnaTapped(tapped);
                if (tapped != null && tapped == _selected && tapped.definition != null && tapped.definition.type == ItemType.Generator)
                {
                    TryActivateGenerator(tapped);
                }

                RefreshQuestScreen();
                RefreshBottomUi();
            }

            _pointerDownItem = null;
            _dragItem = null;
            _isDragging = false;
            RefreshDragonFeedPreview();
        }

        private static float GetDragStartThresholdPixels(ItemInstance item)
        {
            bool useGeneratorThreshold = item != null
                && item.definition != null
                && item.definition.type == ItemType.Generator;
            float dpi = Screen.dpi;
            if (dpi > 0f)
            {
                return useGeneratorThreshold
                    ? Mathf.Clamp(dpi * GeneratorDragThresholdDpiScale, GeneratorDragThresholdMinPixels, GeneratorDragThresholdMaxPixels)
                    : Mathf.Clamp(dpi * ItemDragThresholdDpiScale, ItemDragThresholdMinPixels, ItemDragThresholdMaxPixels);
            }

            return useGeneratorThreshold ? GeneratorDragThresholdFallbackPixels : ItemDragThresholdFallbackPixels;
        }

        private ItemInstance GetPointerUpTapTarget(Vector2 screenPos)
        {
            if (IsActiveItemInstance(_pointerDownItem))
            {
                return _pointerDownItem;
            }

            return TryGetItemAtScreen(screenPos);
        }

        private bool IsActiveItemInstance(ItemInstance item)
        {
            return item != null
                && item.definition != null
                && item.transform != null
                && _items.Contains(item);
        }

        private void ResolveDrop(ItemInstance dragged, Vector2 screenPos)
        {
            RefreshItemSorting(dragged);
            Vector2 dropWorldPos = dragged != null && dragged.transform != null
                ? (Vector2)dragged.transform.position
                : (Vector2)ScreenToWorld(screenPos);

            if (TryFeedDragonByDrop(dragged, dropWorldPos))
            {
                return;
            }

            if (!TryWorldToCell(dropWorldPos, out Vector2Int targetCell))
            {
                StartCoroutine(AnimateMoveToCell(dragged, _dragStartCell, 0.12f));
                return;
            }

            if (targetCell == _dragStartCell)
            {
                StartCoroutine(AnimateMoveToCell(dragged, targetCell, 0.12f));
                return;
            }

            ItemInstance target = GetItem(targetCell);
            if (target == null)
            {
                MoveItem(dragged, targetCell, true);
                SaveState();
                return;
            }

            if (TryGetMergeResult(dragged.definition, target.definition, out string mergedId))
            {
                StartCoroutine(HandleMerge(dragged, target, mergedId, targetCell));
                return;
            }

            SwapItems(dragged, target);
            SaveState();
        }

        private bool TryFeedDragonByDrop(ItemInstance dragged, Vector2 worldPos)
        {
            if (dragged == null)
            {
                return false;
            }

            if (!IsInsideDragonFeedZone(worldPos))
            {
                return false;
            }

            if (!IsFeedableToDragon(dragged.definition))
            {
                string rejectMessage = !string.IsNullOrWhiteSpace(dragged.definition.dragonRejectMessage)
                    ? dragged.definition.dragonRejectMessage
                    : "This crop is not tasty enough yet";
                Color rejectColor = !string.IsNullOrWhiteSpace(dragged.definition.dragonRejectMessage)
                    ? new Color(1f, 0.38f, 0.38f, 1f)
                    : new Color(1f, 0.78f, 0.4f, 1f);
                ShowWorldFeedback(worldPos, rejectMessage, rejectColor);
                StartCoroutine(AnimateMoveToCell(dragged, _dragStartCell, 0.12f));
                return true;
            }

            if (IsEnergyRestoreConsumable(dragged.definition))
            {
                if (GetEnergyRestoreWaste(dragged.definition) >= EnergyRestoreOverflowWasteThreshold)
                {
                    ShowEnergyRestoreOverflowConfirm(dragged);
                    StartCoroutine(AnimateMoveToCell(dragged, _dragStartCell, 0.12f));
                    return true;
                }

                ConsumeEnergyRestoreBarrel(dragged);
                return true;
            }

            if (IsCashOutResource(dragged.definition))
            {
                int amount = Mathf.Max(0, dragged.definition.cashOutAmount);
                ResourceKind resourceKind = dragged.definition.cashOutResource;
                RemoveItem(dragged);
                OnQuestItemFed(dragged.definition);
                AddResource(resourceKind, amount);
                PlaySfx(_dragonFeedSfx, 0.72f);
                FarmergerHaptics.PlayDragonFeed();
                ShowFeedback($"+{amount} {GetResourceDisplayName(resourceKind)}", new Color(0.84f, 1f, 0.72f, 1f));
                PlayDragonFeedReaction(1.08f);
                UpdateSelectionVisuals();
                RefreshHud();
                RefreshQuestScreen();
                SaveState();
                return true;
            }

            int points = GetDragonFeedPoints(dragged.definition);
            RemoveItem(dragged);
            OnQuestItemFed(dragged.definition);
            PlaySfx(_dragonFeedSfx, 0.72f);

            DragonLevelUpResult levelUpResult = AddDragonXp(points);
            if (levelUpResult.leveledUp)
            {
                PlayDragonLevelUpBurst();
                PlayDragonFeedReaction(1.16f);
                if (levelUpResult.boardExpanded)
                {
                    UpdateSelectionVisuals();
                    RefreshHud();
                    SaveState();
                    if (_boardExpansionRoutine != null)
                    {
                        StopCoroutine(_boardExpansionRoutine);
                    }

                    _boardExpansionRoutine = StartCoroutine(HandleBoardExpansionReward(levelUpResult));
                    return true;
                }

                ShowFeedback($"Dragon Lv {_dragonLevel}!", new Color(0.66f, 1f, 0.62f, 1f));
            }
            else
            {
                FarmergerHaptics.PlayDragonFeed();
                ShowFeedback($"+{points} Feed", new Color(0.66f, 1f, 0.74f, 1f));
                PlayDragonFeedReaction(1.08f);
            }

            UpdateSelectionVisuals();
            RefreshHud();
            SaveState();
            return true;
        }

        private void ConsumeEnergyRestoreBarrel(ItemInstance item)
        {
            if (!IsActiveItemInstance(item) || !IsEnergyRestoreConsumable(item.definition))
            {
                return;
            }

            ItemDefinition definition = item.definition;
            ResourceKind resourceKind = definition.restoreResource;
            int oldAmount = GetResourceAmount(resourceKind);
            int restoreAmount = GetEnergyRestoreAmount(definition);
            RemoveItem(item);
            OnQuestItemFed(definition);
            int added = AddResource(resourceKind, restoreAmount);
            int newAmount = GetResourceAmount(resourceKind);

            PlaySfx(_dragonFeedSfx, 0.72f);
            FarmergerHaptics.PlayDragonFeed();
            ShowFeedback($"+{FormatCompactCount(added)} {GetResourceDisplayName(resourceKind)}", new Color(0.84f, 1f, 0.72f, 1f));
            PlayDragonFeedReaction(1.08f);
            UpdateSelectionVisuals();
            RefreshHud();
            PlayCurrencyBarGain(resourceKind, oldAmount, newAmount);
            RefreshQuestScreen();
            SaveState();
        }

        private bool TryActivateGenerator(ItemInstance generator)
        {
            if (generator == null || generator.definition.type != ItemType.Generator)
            {
                return false;
            }

            ResourceKind costResource = generator.definition.spawnCostResource;
            if (GetResourceAmount(costResource) < generator.definition.spawnCost)
            {
                ShowWorldFeedback(generator.transform.position, $"Not enough {GetResourceDisplayName(costResource)}", new Color(1f, 0.45f, 0.45f, 1f));
                StartCoroutine(AnimateShake(generator.transform, 0.16f, 0.09f));
                return false;
            }

            if (!TryFindNearestSpawnCell(generator.cell, out Vector2Int spawnCell))
            {
                ShowWorldFeedback(generator.transform.position, "Board is full", new Color(1f, 0.75f, 0.38f, 1f));
                StartCoroutine(AnimateShake(generator.transform, 0.14f, 0.06f));
                return false;
            }

            SpendResource(costResource, generator.definition.spawnCost);
            RefreshHud();

            string spawnItemId = RollGeneratorSpawn(generator.definition);
            ItemInstance spawned = CreateItem(spawnItemId, spawnCell, false);
            if (spawned == null)
            {
                RefundResource(costResource, generator.definition.spawnCost);
                RefreshHud();
                return false;
            }

            OnQuestGeneratedItem(spawnItemId);
            StartCoroutine(AnimateSpawn(spawned, generator.transform.position, spawnCell));
            RefreshQuestScreen();
            SaveState();
            return true;
        }

        private IEnumerator HandleMerge(ItemInstance a, ItemInstance b, string resultId, Vector2Int resultCell)
        {
            _busy = true;

            Vector3 scaleA = a.transform.localScale;
            Vector3 scaleB = b.transform.localScale;
            float duration = 0.12f;
            float t = 0f;
            while (t < duration)
            {
                t += Time.deltaTime;
                float k = 1f - Mathf.Clamp01(t / duration);
                a.transform.localScale = scaleA * k;
                b.transform.localScale = scaleB * k;
                yield return null;
            }

            RemoveItem(a);
            RemoveItem(b);

            ItemInstance merged = CreateItem(resultId, resultCell, false);
            if (merged != null)
            {
                OnQuestMergeCompleted();
                yield return AnimatePop(merged.transform, merged.baseScale, 1.2f);
                FarmergerHaptics.PlayMerge();
                PlaySfx(_mergeSfx, 0.74f);
                SelectItem(merged);
                ShowFeedback("Merge!", new Color(0.6f, 1f, 0.66f, 1f));
            }

            RefreshQuestScreen();
            SaveState();
            _busy = false;
        }

        private bool TryGetMergeResult(ItemDefinition a, ItemDefinition b, out string resultId)
        {
            resultId = null;
            if (a == null || b == null)
            {
                return false;
            }

            if (!string.Equals(a.id, b.id, StringComparison.Ordinal))
            {
                return false;
            }

            return _mergeNext.TryGetValue(a.id, out resultId);
        }

        private bool TryFindNearestSpawnCell(Vector2Int source, out Vector2Int nearest)
        {
            nearest = new Vector2Int(-1, -1);
            int bestDistance = int.MaxValue;
            List<Vector2Int> candidates = new List<Vector2Int>();

            for (int y = 0; y < rows; y++)
            {
                for (int x = 0; x < columns; x++)
                {
                    if (_grid[x, y] != null)
                    {
                        continue;
                    }

                    int distance = Mathf.Abs(x - source.x) + Mathf.Abs(y - source.y);
                    if (distance < bestDistance)
                    {
                        bestDistance = distance;
                        candidates.Clear();
                        candidates.Add(new Vector2Int(x, y));
                    }
                    else if (distance == bestDistance)
                    {
                        candidates.Add(new Vector2Int(x, y));
                    }
                }
            }

            if (candidates.Count == 0)
            {
                return false;
            }

            nearest = candidates[Random.Range(0, candidates.Count)];
            return true;
        }

        private bool IsInsideDragonFeedZone(Vector2 worldPos)
        {
            if (_dragonRoot == null)
            {
                return false;
            }

            Vector2 feedZoneSize = GetDisplayedDragonRenderSize() * DragonFeedZoneScale;
            Vector2 center = (_dragonBodyTransform != null ? (Vector2)_dragonBodyTransform.position : (Vector2)_dragonRoot.position) + new Vector2(0f, cellSize * DragonFeedZoneCenterOffsetCells);
            float halfWidth = feedZoneSize.x * 0.48f;
            float halfHeight = feedZoneSize.y * 0.56f;
            return Mathf.Abs(worldPos.x - center.x) <= halfWidth && Mathf.Abs(worldPos.y - center.y) <= halfHeight;
        }

        private bool IsFeedableToDragon(ItemDefinition definition)
        {
            return definition != null
                && ((definition.type == ItemType.Crop && definition.satiety > 0)
                    || IsCashOutResource(definition)
                    || IsEnergyRestoreConsumable(definition));
        }

        private static bool IsCashOutResource(ItemDefinition definition)
        {
            return definition != null && definition.cashOutAmount > 0;
        }

        private static bool IsEnergyRestoreConsumable(ItemDefinition definition)
        {
            return definition != null && definition.restorePercentBps > 0;
        }

        private int GetChiliSeedIncome(ItemDefinition definition)
        {
            return definition != null ? Mathf.Max(0, definition.seedIncome) : 0;
        }

        private int GetWaterIncome(ItemDefinition definition)
        {
            return definition != null ? Mathf.Max(0, definition.waterIncome) : 0;
        }

        private int GetEffectiveSeedIncome(ItemDefinition definition)
        {
            return GetChiliSeedIncome(definition);
        }

        private int GetEffectiveWaterIncome(ItemDefinition definition)
        {
            return GetWaterIncome(definition);
        }

        private int GetSeedsCap()
        {
            return Mathf.Max(startingSeeds, maxSeeds);
        }

        private int GetWaterCap()
        {
            return Mathf.Max(startingWater, maxWater);
        }

        private int GetFertilizerCap()
        {
            return Mathf.Max(startingFertilizer, maxFertilizer);
        }

        private int GetResourceCap(ResourceKind resourceKind)
        {
            switch (resourceKind)
            {
                case ResourceKind.Seeds:
                    return GetSeedsCap();
                case ResourceKind.Water:
                    return GetWaterCap();
                case ResourceKind.Fertilizer:
                    return GetFertilizerCap();
                default:
                    return int.MaxValue;
            }
        }

        private int GetEnergyRestoreAmount(ItemDefinition definition)
        {
            if (!IsEnergyRestoreConsumable(definition))
            {
                return 0;
            }

            int cap = GetResourceCap(definition.restoreResource);
            long amount = ((long)Mathf.Max(0, cap) * Mathf.Max(0, definition.restorePercentBps)) / 10000L;
            if (amount <= 0L)
            {
                return 0;
            }

            return amount > int.MaxValue ? int.MaxValue : (int)amount;
        }

        private int GetEnergyRestoreWaste(ItemDefinition definition)
        {
            if (!IsEnergyRestoreConsumable(definition))
            {
                return 0;
            }

            int amount = GetEnergyRestoreAmount(definition);
            int current = GetResourceAmount(definition.restoreResource);
            int cap = GetResourceCap(definition.restoreResource);
            long overflow = (long)current + amount - cap;
            if (overflow <= 0L)
            {
                return 0;
            }

            return overflow > int.MaxValue ? int.MaxValue : (int)overflow;
        }

        private void ClampResourcesToCaps()
        {
            _seeds = Mathf.Clamp(_seeds, 0, GetSeedsCap());
            _water = Mathf.Clamp(_water, 0, GetWaterCap());
            _fertilizer = Mathf.Clamp(_fertilizer, 0, GetFertilizerCap());
        }

        private int AddSeeds(long amount)
        {
            return AddCapped(ref _seeds, amount, GetSeedsCap());
        }

        private int AddWater(long amount)
        {
            return AddCapped(ref _water, amount, GetWaterCap());
        }

        private int AddFertilizer(long amount)
        {
            return AddCapped(ref _fertilizer, amount, GetFertilizerCap());
        }

        private int AddResource(ResourceKind resourceKind, int amount)
        {
            if (amount <= 0)
            {
                return 0;
            }

            switch (resourceKind)
            {
                case ResourceKind.Seeds:
                    return AddSeeds(amount);
                case ResourceKind.Water:
                    return AddWater(amount);
                case ResourceKind.Fertilizer:
                    return AddFertilizer(amount);
                case ResourceKind.Straw:
                    _straw += amount;
                    return amount;
                case ResourceKind.Wood:
                    _wood += amount;
                    return amount;
                case ResourceKind.Stone:
                    _stone += amount;
                    return amount;
                case ResourceKind.Steel:
                    _steel += amount;
                    return amount;
                case ResourceKind.Glass:
                    _glass += amount;
                    return amount;
                default:
                    return 0;
            }
        }

        private int GetResourceAmount(ResourceKind resourceKind)
        {
            switch (resourceKind)
            {
                case ResourceKind.Seeds:
                    return _seeds;
                case ResourceKind.Water:
                    return _water;
                case ResourceKind.Fertilizer:
                    return _fertilizer;
                case ResourceKind.Straw:
                    return _straw;
                case ResourceKind.Wood:
                    return _wood;
                case ResourceKind.Stone:
                    return _stone;
                case ResourceKind.Steel:
                    return _steel;
                case ResourceKind.Glass:
                    return _glass;
                default:
                    return 0;
            }
        }

        private bool SpendResource(ResourceKind resourceKind, int amount)
        {
            if (amount <= 0)
            {
                return true;
            }

            if (GetResourceAmount(resourceKind) < amount)
            {
                return false;
            }

            switch (resourceKind)
            {
                case ResourceKind.Seeds:
                    _seeds -= amount;
                    return true;
                case ResourceKind.Water:
                    _water -= amount;
                    return true;
                case ResourceKind.Fertilizer:
                    _fertilizer -= amount;
                    return true;
                case ResourceKind.Straw:
                    _straw -= amount;
                    return true;
                case ResourceKind.Wood:
                    _wood -= amount;
                    return true;
                case ResourceKind.Stone:
                    _stone -= amount;
                    return true;
                case ResourceKind.Steel:
                    _steel -= amount;
                    return true;
                case ResourceKind.Glass:
                    _glass -= amount;
                    return true;
                default:
                    return false;
            }
        }

        private void RefundResource(ResourceKind resourceKind, int amount)
        {
            if (amount <= 0)
            {
                return;
            }

            switch (resourceKind)
            {
                case ResourceKind.Seeds:
                    AddSeeds(amount);
                    break;
                case ResourceKind.Water:
                    AddWater(amount);
                    break;
                case ResourceKind.Fertilizer:
                    AddFertilizer(amount);
                    break;
                case ResourceKind.Straw:
                    _straw += amount;
                    break;
                case ResourceKind.Wood:
                    _wood += amount;
                    break;
                case ResourceKind.Stone:
                    _stone += amount;
                    break;
                case ResourceKind.Steel:
                    _steel += amount;
                    break;
                case ResourceKind.Glass:
                    _glass += amount;
                    break;
            }

            ClampResourcesToCaps();
        }

        private static string GetResourceDisplayName(ResourceKind resourceKind)
        {
            switch (resourceKind)
            {
                case ResourceKind.Seeds:
                    return "Seeds";
                case ResourceKind.Water:
                    return "Water";
                case ResourceKind.Fertilizer:
                    return "Fertilizer";
                case ResourceKind.Straw:
                    return "Hay";
                case ResourceKind.Wood:
                    return "Wood";
                case ResourceKind.Stone:
                    return "Stone";
                case ResourceKind.Steel:
                    return "Steel";
                case ResourceKind.Glass:
                    return "Glass";
                default:
                    return "Resource";
            }
        }

        private static string GetResourceUiSpriteResource(ResourceKind resourceKind)
        {
            switch (resourceKind)
            {
                case ResourceKind.Seeds:
                    return "currency_seed_icon";
                case ResourceKind.Water:
                    return "currency_water_icon";
                case ResourceKind.Fertilizer:
                    return "currency_fertilizer_icon";
                case ResourceKind.Straw:
                    return "currency_straw_icon";
                case ResourceKind.Wood:
                    return "currency_wood_icon";
                case ResourceKind.Stone:
                    return "currency_stone_icon";
                case ResourceKind.Steel:
                    return "currency_steel_icon";
                case ResourceKind.Glass:
                    return "currency_glass_icon";
                default:
                    return string.Empty;
            }
        }

        private static string GetResourceFallbackLabel(ResourceKind resourceKind)
        {
            switch (resourceKind)
            {
                case ResourceKind.Seeds:
                    return "S";
                case ResourceKind.Water:
                    return "W";
                case ResourceKind.Fertilizer:
                    return "F";
                case ResourceKind.Straw:
                    return "HY";
                case ResourceKind.Wood:
                    return "WD";
                case ResourceKind.Stone:
                    return "RO";
                case ResourceKind.Steel:
                    return "FE";
                case ResourceKind.Glass:
                    return "GL";
                default:
                    return "?";
            }
        }

        private static int AddCapped(ref int currentValue, long amount, int cap)
        {
            if (amount <= 0 || currentValue >= cap)
            {
                return 0;
            }

            long remaining = cap - currentValue;
            int added = (int)Math.Min(amount, remaining);
            currentValue += added;
            return added;
        }

        private static long GetCurrentUnixTimeSeconds()
        {
            return DateTimeOffset.UtcNow.ToUnixTimeSeconds();
        }

        private static string FormatCompactCount(int value)
        {
            int absoluteValue = Mathf.Abs(value);
            if (absoluteValue < 10000)
            {
                return value.ToString(CultureInfo.InvariantCulture);
            }

            float compactValue = value / 1000f;
            if (Mathf.Abs(compactValue - Mathf.Round(compactValue)) < 0.05f)
            {
                return $"{Mathf.RoundToInt(compactValue).ToString(CultureInfo.InvariantCulture)}k";
            }

            return $"{compactValue.ToString("0.#", CultureInfo.InvariantCulture)}k";
        }

        private void ResumeOfflineProduction()
        {
            if (_suppressAutoSave || _grid == null)
            {
                return;
            }

            if (ApplyOfflineProductionSinceLastSave())
            {
                SaveState();
            }
        }

        private bool ApplyOfflineProductionSinceLastSave()
        {
            long nowUnixSeconds = GetCurrentUnixTimeSeconds();
            if (_lastSavedUnixSeconds <= 0)
            {
                _lastSavedUnixSeconds = nowUnixSeconds;
                return false;
            }

            long elapsedSeconds = Math.Max(0L, nowUnixSeconds - _lastSavedUnixSeconds);
            _lastSavedUnixSeconds = nowUnixSeconds;
            if (elapsedSeconds <= 0)
            {
                return false;
            }

            double totalProgressTime = _seedTickTimer + elapsedSeconds;
            int tickCount = totalProgressTime >= (double)int.MaxValue * ChiliSeedTickInterval
                ? int.MaxValue
                : Mathf.Max(0, (int)(totalProgressTime / ChiliSeedTickInterval));

            _seedTickTimer = (float)(totalProgressTime - (tickCount * ChiliSeedTickInterval));
            bool producedAny = ApplyResourceProductionTicks(tickCount, false);
            if (producedAny)
            {
                RefreshHud();
            }

            return true;
        }

        private string RollGeneratorSpawn(ItemDefinition definition)
        {
            if (definition == null)
            {
                return null;
            }

            if (definition.spawnPoolIds == null || definition.spawnPoolIds.Length == 0)
            {
                return definition.spawnItemId;
            }

            int totalWeight = 0;
            for (int i = 0; i < definition.spawnPoolIds.Length; i++)
            {
                totalWeight += Mathf.Max(0, definition.spawnPoolWeights[i]);
            }

            if (totalWeight <= 0)
            {
                return definition.spawnPoolIds[0];
            }

            int roll = Random.Range(0, totalWeight);
            for (int i = 0; i < definition.spawnPoolIds.Length; i++)
            {
                int weight = Mathf.Max(0, definition.spawnPoolWeights[i]);
                if (roll < weight)
                {
                    return definition.spawnPoolIds[i];
                }

                roll -= weight;
            }

            return definition.spawnPoolIds[definition.spawnPoolIds.Length - 1];
        }

        private string GetGeneratorDropSummary(ItemDefinition definition)
        {
            if (definition == null || definition.spawnPoolIds == null || definition.spawnPoolIds.Length == 0)
            {
                return "-";
            }

            int totalWeight = 0;
            for (int i = 0; i < definition.spawnPoolIds.Length; i++)
            {
                totalWeight += Mathf.Max(0, definition.spawnPoolWeights[i]);
            }

            if (totalWeight <= 0)
            {
                totalWeight = definition.spawnPoolIds.Length;
            }

            List<string> parts = new List<string>();
            for (int i = 0; i < definition.spawnPoolIds.Length; i++)
            {
                string itemId = definition.spawnPoolIds[i];
                int weight = (definition.spawnPoolWeights != null && i < definition.spawnPoolWeights.Length)
                    ? Mathf.Max(0, definition.spawnPoolWeights[i])
                    : 1;
                int chance = Mathf.RoundToInt((weight / (float)totalWeight) * 100f);
                string itemName = _definitions.TryGetValue(itemId, out ItemDefinition spawnedDef) ? spawnedDef.name : itemId;
                parts.Add($"{itemName} {chance}%");
            }

            return string.Join(" | ", parts.ToArray());
        }

        private int GetDragonFeedPoints(ItemDefinition definition)
        {
            return IsFeedableToDragon(definition) ? Mathf.Max(0, definition.satiety) : 0;
        }

        private int GetDragonXpToNextLevel(int level)
        {
            int normalizedLevel = Mathf.Max(1, level);
            return Mathf.RoundToInt(30f * Mathf.Pow(2f, normalizedLevel - 1));
        }

        private DragonLevelUpResult AddDragonXp(int amount)
        {
            DragonLevelUpResult result = new DragonLevelUpResult
            {
                previousLevel = Mathf.Max(1, _dragonLevel),
                currentLevel = Mathf.Max(1, _dragonLevel),
                previousBoardSize = new Vector2Int(columns, rows),
                targetBoardSize = new Vector2Int(columns, rows),
                leveledUp = false,
                boardExpanded = false
            };

            if (amount <= 0)
            {
                return result;
            }

            _dragonXp += amount;
            while (_dragonXp >= GetDragonXpToNextLevel(_dragonLevel))
            {
                _dragonXp -= GetDragonXpToNextLevel(_dragonLevel);
                _dragonLevel++;
                result.leveledUp = true;
            }

            RefreshDragonProgress();
            result.currentLevel = _dragonLevel;
            result.targetBoardSize = GetBoardSizeForDragonLevel(_dragonLevel);
            result.boardExpanded = result.targetBoardSize.x > result.previousBoardSize.x
                || result.targetBoardSize.y > result.previousBoardSize.y;
            return result;
        }

        private void AdvanceResourceProduction(float deltaTime)
        {
            if (deltaTime <= 0f)
            {
                return;
            }

            _seedTickTimer += deltaTime;
            bool producedAny = false;
            while (_seedTickTimer >= ChiliSeedTickInterval)
            {
                _seedTickTimer -= ChiliSeedTickInterval;
                producedAny |= ApplyResourceProductionTicks(1, true);
            }

            if (producedAny)
            {
                RefreshHud();
                SaveState();
            }
        }

        private bool ApplyResourceProductionTicks(int tickCount, bool animatePopups)
        {
            if (tickCount <= 0)
            {
                return false;
            }

            bool producedAny = false;
            for (int i = 0; i < _items.Count; i++)
            {
                ItemInstance item = _items[i];
                if (item == null || item.transform == null)
                {
                    continue;
                }

                long seedGain = (long)GetEffectiveSeedIncome(item.definition) * tickCount;
                int addedSeeds = AddSeeds(seedGain);
                if (addedSeeds > 0)
                {
                    producedAny = true;
                    if (animatePopups)
                    {
                        StartCoroutine(AnimateResourceGainPopup(item.transform.position, addedSeeds, _seedPopupSprite, new Color(1f, 0.95f, 0.66f, 1f), "SeedGainPopup"));
                    }
                }

                long waterGain = (long)GetEffectiveWaterIncome(item.definition) * tickCount;
                int addedWater = AddWater(waterGain);
                if (addedWater > 0)
                {
                    producedAny = true;
                    if (animatePopups)
                    {
                        StartCoroutine(AnimateResourceGainPopup(item.transform.position, addedWater, _waterPopupSprite, new Color(0.74f, 0.92f, 1f, 1f), "WaterGainPopup"));
                    }
                }
            }

            return producedAny;
        }

        private IEnumerator AnimateResourceGainPopup(Vector3 worldPosition, int amount, Sprite iconSprite, Color labelColor, string popupName)
        {
            GameObject root = new GameObject(popupName);
            root.transform.SetParent(transform);
            Vector3 start = worldPosition + new Vector3(0f, cellSize * 0.42f, 0f);
            Vector3 end = start + new Vector3(0f, cellSize * 0.45f, 0f);
            root.transform.position = start;

            SpriteRenderer iconRenderer = null;
            if (iconSprite != null)
            {
                GameObject icon = new GameObject("Icon");
                icon.transform.SetParent(root.transform);
                icon.transform.localPosition = new Vector3(-cellSize * 0.16f, 0f, 0f);
                icon.transform.localScale = Vector3.one * (cellSize * 0.22f);
                iconRenderer = icon.AddComponent<SpriteRenderer>();
                iconRenderer.sprite = iconSprite;
                iconRenderer.sortingOrder = 48;
                iconRenderer.color = Color.white;
            }

            GameObject label = new GameObject("Label");
            label.transform.SetParent(root.transform);
            label.transform.localPosition = new Vector3(cellSize * 0.06f, 0f, 0f);
            List<TextMesh> popupTexts = CreateOutlinedTextMeshes(
                label.transform,
                $"+{amount}",
                56,
                0.05f,
                labelColor,
                new Color(0.02f, 0.02f, 0.03f, 0.96f),
                cellSize * 0.02f,
                49,
                TextAnchor.MiddleLeft,
                TextAlignment.Left,
                FontStyle.Bold);

            float duration = 0.8f;
            float t = 0f;
            Color[] textColors = new Color[popupTexts.Count];
            for (int i = 0; i < popupTexts.Count; i++)
            {
                textColors[i] = popupTexts[i].color;
            }

            Color iconColor = iconRenderer != null ? iconRenderer.color : Color.white;
            while (t < duration)
            {
                t += Time.deltaTime;
                float p = Mathf.Clamp01(t / duration);
                root.transform.position = Vector3.Lerp(start, end, p);
                float alpha = 1f - p;

                for (int i = 0; i < popupTexts.Count; i++)
                {
                    Color baseColor = textColors[i];
                    popupTexts[i].color = new Color(baseColor.r, baseColor.g, baseColor.b, alpha);
                }

                if (iconRenderer != null)
                {
                    iconRenderer.color = new Color(iconColor.r, iconColor.g, iconColor.b, alpha);
                }

                yield return null;
            }

            Destroy(root);
        }

        private void PlayDragonFeedReaction(float peakScale)
        {
            if (_dragonBodyTransform == null)
            {
                return;
            }

            if (_dragonFeedRoutine != null)
            {
                StopCoroutine(_dragonFeedRoutine);
                _dragonFeedRoutine = null;
            }

            _dragonFeedPreviewActive = false;
            _dragonBodyTransform.localScale = _dragonBodyBaseScale;

            if (_dragonBodyRenderer != null && _dragonIdleSprite != null)
            {
                _dragonBodyRenderer.sprite = _dragonIdleSprite;
            }

            _dragonFeedRoutine = StartCoroutine(DragonFeedReaction(peakScale));
        }

        private void PlayDragonLevelUpBurst()
        {
            if (_dragonLevelUpHapticsRoutine != null)
            {
                StopCoroutine(_dragonLevelUpHapticsRoutine);
            }

            _dragonLevelUpHapticsRoutine = StartCoroutine(DragonLevelUpHapticsBurst());
        }

        private IEnumerator DragonLevelUpHapticsBurst()
        {
            float[] delays = { 0.045f, 0.045f, 0.05f };
            for (int i = 0; i < 4; i++)
            {
                FarmergerHaptics.PlayDragonLevelUpPulse();
                if (i < delays.Length)
                {
                    yield return new WaitForSecondsRealtime(delays[i]);
                }
            }

            _dragonLevelUpHapticsRoutine = null;
        }

        private IEnumerator HandleBoardExpansionReward(DragonLevelUpResult result)
        {
            _busy = true;
            ShowBoardExpansionPopup(result);

            while (_boardExpansionPopupVisible)
            {
                yield return null;
            }

            yield return AnimateBoardExpansionSequence(result);

            _boardExpansionRoutine = null;
            _busy = false;
        }

        private void ShowBoardExpansionPopup(DragonLevelUpResult result)
        {
            _pendingBoardExpansionResult = result;
            if (_hud == null || _hud.levelUpOverlayRoot == null || _hud.levelUpOverlayGroup == null)
            {
                _boardExpansionPopupVisible = false;
                return;
            }

            _hud.levelUpTitle.text = "Dragon Level Up!";
            _hud.levelUpBodyPrimary.text = $"Dragon level increased to Lv {Mathf.Max(1, result.currentLevel)}!";
            _hud.levelUpBodySecondary.text = $"Farm size increased to {result.targetBoardSize.x}x{result.targetBoardSize.y}.";
            _hud.levelUpFooter.text = "Tap to continue";

            _hud.levelUpOverlayRoot.gameObject.SetActive(true);
            _hud.levelUpOverlayGroup.alpha = 0f;
            _hud.levelUpCard.localScale = Vector3.one * 0.92f;

            _boardExpansionPopupVisible = true;
            _boardExpansionPopupDismissAtTime = Time.unscaledTime + BoardExpansionPopupDismissDelay;
            _boardExpansionPopupDismissArmed = false;

            if (_levelUpPopupRoutine != null)
            {
                StopCoroutine(_levelUpPopupRoutine);
            }

            _levelUpPopupRoutine = StartCoroutine(AnimateLevelUpPopupIntro());
        }

        private IEnumerator AnimateLevelUpPopupIntro()
        {
            if (_hud == null || _hud.levelUpOverlayGroup == null || _hud.levelUpCard == null)
            {
                yield break;
            }

            float duration = 0.18f;
            float t = 0f;
            while (t < duration)
            {
                t += Time.unscaledDeltaTime;
                float p = Mathf.Clamp01(t / duration);
                float eased = 1f - Mathf.Pow(1f - p, 3f);
                _hud.levelUpOverlayGroup.alpha = eased;
                _hud.levelUpCard.localScale = Vector3.Lerp(Vector3.one * 0.92f, Vector3.one, eased);
                yield return null;
            }

            _hud.levelUpOverlayGroup.alpha = 1f;
            _hud.levelUpCard.localScale = Vector3.one;
            _levelUpPopupRoutine = null;
        }

        private void UpdateLevelUpPopupVisuals()
        {
            if (!_boardExpansionPopupVisible || _hud == null || _hud.levelUpFooter == null)
            {
                return;
            }

            bool canDismiss = Time.unscaledTime >= _boardExpansionPopupDismissAtTime;
            Color footerColor = canDismiss
                ? Color.Lerp(new Color(0.93f, 0.84f, 0.45f, 0.78f), new Color(1f, 0.96f, 0.7f, 1f), (Mathf.Sin(Time.unscaledTime * 7f) + 1f) * 0.5f)
                : new Color(0.85f, 0.8f, 0.64f, 0.42f);
            _hud.levelUpFooter.color = footerColor;
        }

        private void HandleLevelUpPopupInput(bool down, bool up)
        {
            if (!_boardExpansionPopupVisible)
            {
                return;
            }

            if (Time.unscaledTime < _boardExpansionPopupDismissAtTime)
            {
                if (up)
                {
                    _boardExpansionPopupDismissArmed = false;
                }

                return;
            }

            if (down)
            {
                _boardExpansionPopupDismissArmed = true;
            }

            if (!up || !_boardExpansionPopupDismissArmed)
            {
                return;
            }

            _boardExpansionPopupDismissArmed = false;
            HideBoardExpansionPopup();
        }

        private void HideBoardExpansionPopup()
        {
            _boardExpansionPopupVisible = false;
            _boardExpansionPopupDismissArmed = false;

            if (_levelUpPopupRoutine != null)
            {
                StopCoroutine(_levelUpPopupRoutine);
                _levelUpPopupRoutine = null;
            }

            if (_hud == null || _hud.levelUpOverlayRoot == null || _hud.levelUpOverlayGroup == null || _hud.levelUpCard == null)
            {
                return;
            }

            _hud.levelUpOverlayGroup.alpha = 0f;
            _hud.levelUpCard.localScale = Vector3.one;
            _hud.levelUpOverlayRoot.gameObject.SetActive(false);
        }

        private IEnumerator AnimateBoardExpansionSequence(DragonLevelUpResult result)
        {
            if (!result.boardExpanded || !TryExpandBoardState(result.targetBoardSize))
            {
                TryResizeBoard(result.targetBoardSize, false);
                RefreshHud();
                SaveState();
                yield break;
            }

            Vector2Int previousBoardSize = result.previousBoardSize;
            Vector2 boardFrameStartSize = GetBoardFrameSize(previousBoardSize.x, previousBoardSize.y);
            Vector2 boardFrameTargetSize = GetBoardFrameSize(result.targetBoardSize.x, result.targetBoardSize.y);
            EnsureBoardFrameRenderer();
            SetBoardFrameSize(boardFrameStartSize);

            Dictionary<Vector2Int, Vector3> existingCellStartPositions = new Dictionary<Vector2Int, Vector3>();
            foreach (KeyValuePair<Vector2Int, BoardCellView> pair in _boardCellViews)
            {
                if (pair.Value != null && pair.Value.root != null)
                {
                    existingCellStartPositions[pair.Key] = pair.Value.root.position;
                }
            }

            Dictionary<ItemInstance, Vector3> itemStartPositions = new Dictionary<ItemInstance, Vector3>();
            for (int i = 0; i < _items.Count; i++)
            {
                ItemInstance item = _items[i];
                if (item != null && item.transform != null)
                {
                    itemStartPositions[item] = item.transform.position;
                }
            }

            CameraPose startPose = new CameraPose
            {
                position = _cameraBasePosition,
                orthographicSize = _cameraBaseOrthographicSize
            };
            CameraPose targetPose = GetCameraPose(columns, rows, GetCurrentBoardViewMode());
            Vector3 dragonStartPos = _dragonRoot != null ? _dragonRoot.position : Vector3.zero;
            Vector3 dragonTargetPos = GetDragonBasePosition(columns, rows);
            List<Vector2Int> newCells = GetBoardExpansionCells(previousBoardSize, result.targetBoardSize);

            if (_cellSelectionRenderer != null)
            {
                _cellSelectionRenderer.enabled = false;
            }

            for (int i = 0; i < newCells.Count; i++)
            {
                BoardCellView view = EnsureBoardCellView(newCells[i]);
                if (view != null && view.root != null)
                {
                    view.root.gameObject.SetActive(false);
                    view.root.localScale = Vector3.one;
                    view.fill.color = view.fillColor;
                    view.border.color = view.borderColor;
                }
            }

            yield return AnimateBoardExistingLayoutTransition(existingCellStartPositions, itemStartPositions, dragonStartPos, dragonTargetPos, startPose, targetPose, boardFrameStartSize, boardFrameTargetSize);

            for (int i = 0; i < newCells.Count; i++)
            {
                if (_boardCellViews.TryGetValue(newCells[i], out BoardCellView view))
                {
                    yield return AnimateBoardCellLanding(view);
                    if (i < newCells.Count - 1)
                    {
                        yield return new WaitForSeconds(BoardExpansionLandingInterval);
                    }
                }
            }

            yield return AnimateBoardExpansionHighlight(newCells);

            RefreshDragonLayout();
            UpdateSelectionVisuals();
            RefreshHud();
            ShowFeedback($"Farm Expanded to {columns}x{rows}!", new Color(1f, 0.93f, 0.58f, 1f));
            SaveState();
        }

        private IEnumerator AnimateBoardExistingLayoutTransition(
            Dictionary<Vector2Int, Vector3> existingCellStartPositions,
            Dictionary<ItemInstance, Vector3> itemStartPositions,
            Vector3 dragonStartPos,
            Vector3 dragonTargetPos,
            CameraPose startPose,
            CameraPose targetPose,
            Vector2 boardFrameStartSize,
            Vector2 boardFrameTargetSize)
        {
            float t = 0f;
            while (t < BoardExpansionExistingPhaseDuration)
            {
                t += Time.deltaTime;
                float p = Mathf.Clamp01(t / BoardExpansionExistingPhaseDuration);
                float eased = 1f - Mathf.Pow(1f - p, 3f);
                float cellScale = Mathf.Lerp(1.12f, 1f, eased);

                foreach (KeyValuePair<Vector2Int, Vector3> pair in existingCellStartPositions)
                {
                    if (_boardCellViews.TryGetValue(pair.Key, out BoardCellView view) && view != null && view.root != null)
                    {
                        view.root.position = Vector3.Lerp(pair.Value, CellToWorld(pair.Key), eased);
                        view.root.localScale = Vector3.one * cellScale;
                    }
                }

                foreach (KeyValuePair<ItemInstance, Vector3> pair in itemStartPositions)
                {
                    ItemInstance item = pair.Key;
                    if (item == null || item.transform == null)
                    {
                        continue;
                    }

                    item.transform.position = Vector3.Lerp(pair.Value, CellToWorld(item.cell), eased);
                    item.transform.localScale = Vector3.Lerp(item.transform.localScale, item.baseScale, 0.2f);
                }

                if (_dragonRoot != null)
                {
                    _dragonBasePos = Vector3.Lerp(dragonStartPos, dragonTargetPos, eased);
                    _dragonRoot.position = _dragonBasePos;
                }

                SetBoardFrameSize(Vector2.Lerp(boardFrameStartSize, boardFrameTargetSize, eased));
                ApplyCameraPose(LerpCameraPose(startPose, targetPose, eased));
                yield return null;
            }

            foreach (KeyValuePair<Vector2Int, Vector3> pair in existingCellStartPositions)
            {
                if (_boardCellViews.TryGetValue(pair.Key, out BoardCellView view) && view != null && view.root != null)
                {
                    view.root.position = CellToWorld(pair.Key);
                    view.root.localScale = Vector3.one;
                }
            }

            foreach (KeyValuePair<ItemInstance, Vector3> pair in itemStartPositions)
            {
                ItemInstance item = pair.Key;
                if (item == null || item.transform == null)
                {
                    continue;
                }

                item.transform.position = CellToWorld(item.cell);
                item.transform.localScale = item.baseScale;
            }

            if (_dragonRoot != null)
            {
                _dragonBasePos = dragonTargetPos;
                _dragonRoot.position = _dragonBasePos;
            }

            SetBoardFrameSize(boardFrameTargetSize);
            ApplyCameraPose(targetPose);
        }

        private IEnumerator AnimateBoardCellLanding(BoardCellView view)
        {
            if (view == null || view.root == null)
            {
                yield break;
            }

            Vector3 endPosition = CellToWorld(view.cell);
            Vector3 startPosition = endPosition + new Vector3(0f, cellSize * BoardExpansionLandingHeightCells, 0f);
            view.root.gameObject.SetActive(true);
            view.root.position = startPosition;
            view.root.localScale = Vector3.one * 1.42f;
            view.fill.color = view.fillColor;
            view.border.color = view.borderColor;

            float t = 0f;
            while (t < BoardExpansionLandingDuration)
            {
                t += Time.deltaTime;
                float p = Mathf.Clamp01(t / BoardExpansionLandingDuration);
                float eased = 1f - Mathf.Pow(1f - p, 4f);
                view.root.position = Vector3.Lerp(startPosition, endPosition, eased);
                view.root.localScale = Vector3.one * Mathf.Lerp(1.42f, 1f, eased);
                yield return null;
            }

            view.root.position = endPosition;
            view.root.localScale = Vector3.one;

            StartCoroutine(AnimateBoardDustBurst(endPosition));
            FarmergerHaptics.PlayBoardExpansionLanding();
            PlaySfx(_boardExpansionSfx, 0.76f);
            PlayBoardExpansionCameraShake();
            yield return AnimatePop(view.root, Vector3.one, 1.08f);
        }

        private IEnumerator AnimateBoardExpansionHighlight(List<Vector2Int> cells)
        {
            if (cells == null || cells.Count == 0)
            {
                yield break;
            }

            float duration = 0.24f;
            float t = 0f;
            while (t < duration)
            {
                t += Time.deltaTime;
                float p = Mathf.Clamp01(t / duration);
                float fade = 1f - p;
                for (int i = 0; i < cells.Count; i++)
                {
                    if (_boardCellViews.TryGetValue(cells[i], out BoardCellView view) && view != null && view.root != null)
                    {
                        view.fill.color = Color.Lerp(view.fillColor, BoardExpansionHighlightColor, fade * 0.8f);
                        view.border.color = Color.Lerp(view.borderColor, BoardExpansionHighlightColor, fade);
                        view.root.localScale = Vector3.one * Mathf.Lerp(1.04f, 1f, p);
                    }
                }

                yield return null;
            }

            for (int i = 0; i < cells.Count; i++)
            {
                if (_boardCellViews.TryGetValue(cells[i], out BoardCellView view) && view != null && view.root != null)
                {
                    view.fill.color = view.fillColor;
                    view.border.color = view.borderColor;
                    view.root.localScale = Vector3.one;
                }
            }
        }

        private IEnumerator AnimateBoardDustBurst(Vector3 worldPosition)
        {
            const int particleCount = 5;
            GameObject root = new GameObject("BoardExpansionDust");
            root.transform.SetParent(transform);
            root.transform.position = worldPosition + new Vector3(0f, -cellSize * 0.08f, 0f);

            SpriteRenderer[] renderers = new SpriteRenderer[particleCount];
            Vector3[] startOffsets = new Vector3[particleCount];
            Vector3[] endOffsets = new Vector3[particleCount];
            float[] startScales = new float[particleCount];

            for (int i = 0; i < particleCount; i++)
            {
                GameObject puff = new GameObject($"Dust_{i}");
                puff.transform.SetParent(root.transform);
                float angle = Mathf.Lerp(-65f, 65f, particleCount <= 1 ? 0.5f : i / (float)(particleCount - 1));
                float radians = angle * Mathf.Deg2Rad;
                startOffsets[i] = new Vector3(Mathf.Cos(radians), Mathf.Sin(radians) * 0.35f, 0f) * (cellSize * Random.Range(0.04f, 0.1f));
                endOffsets[i] = startOffsets[i] + new Vector3(Mathf.Cos(radians), Mathf.Abs(Mathf.Sin(radians)) * 0.55f, 0f) * (cellSize * Random.Range(0.18f, 0.32f));
                startScales[i] = cellSize * Random.Range(0.1f, 0.18f);
                puff.transform.localPosition = startOffsets[i];
                puff.transform.localScale = Vector3.one * startScales[i];

                SpriteRenderer renderer = puff.AddComponent<SpriteRenderer>();
                renderer.sprite = _solidSprite;
                renderer.color = BoardExpansionDustColor;
                renderer.sortingOrder = 2;
                renderers[i] = renderer;
            }

            float duration = 0.28f;
            float t = 0f;
            while (t < duration)
            {
                t += Time.deltaTime;
                float p = Mathf.Clamp01(t / duration);
                float eased = 1f - Mathf.Pow(1f - p, 2.3f);
                float alpha = 1f - p;
                for (int i = 0; i < particleCount; i++)
                {
                    if (renderers[i] == null)
                    {
                        continue;
                    }

                    Transform particle = renderers[i].transform;
                    particle.localPosition = Vector3.Lerp(startOffsets[i], endOffsets[i], eased);
                    particle.localScale = Vector3.one * Mathf.Lerp(startScales[i], startScales[i] * 2.8f, eased);
                    Color color = BoardExpansionDustColor;
                    color.a *= alpha;
                    renderers[i].color = color;
                }

                yield return null;
            }

            Destroy(root);
        }

        private void PlayBoardExpansionCameraShake()
        {
            if (_cameraShakeRoutine != null)
            {
                StopCoroutine(_cameraShakeRoutine);
            }

            _cameraShakeRoutine = StartCoroutine(AnimateCameraShake(BoardExpansionCameraShakeDuration, BoardExpansionCameraShakeAmplitude));
        }

        private IEnumerator AnimateCameraShake(float duration, float amplitude)
        {
            float t = 0f;
            while (t < duration)
            {
                t += Time.deltaTime;
                float p = Mathf.Clamp01(t / duration);
                float damping = 1f - p;
                _cameraShakeOffset = new Vector3(
                    Mathf.Sin(t * 82f) * amplitude * damping,
                    Mathf.Sin(t * 61f + 0.6f) * amplitude * 0.35f * damping,
                    0f);
                ApplyCameraTransform();
                yield return null;
            }

            _cameraShakeOffset = Vector3.zero;
            ApplyCameraTransform();
            _cameraShakeRoutine = null;
        }

        private bool TryExpandBoardState(Vector2Int targetSize)
        {
            int targetColumns = Mathf.Max(columns, Mathf.Max(1, targetSize.x));
            int targetRows = Mathf.Max(rows, Mathf.Max(1, targetSize.y));
            if (targetColumns == columns && targetRows == rows)
            {
                return false;
            }

            ItemInstance[,] expandedGrid = new ItemInstance[targetColumns, targetRows];
            for (int i = 0; i < _items.Count; i++)
            {
                ItemInstance item = _items[i];
                if (item == null)
                {
                    continue;
                }

                if (item.cell.x < 0 || item.cell.x >= targetColumns || item.cell.y < 0 || item.cell.y >= targetRows)
                {
                    return false;
                }

                expandedGrid[item.cell.x, item.cell.y] = item;
            }

            columns = targetColumns;
            rows = targetRows;
            _grid = expandedGrid;
            RefreshAllItemSorting();
            return true;
        }

        private List<Vector2Int> GetBoardExpansionCells(Vector2Int previousSize, Vector2Int targetSize)
        {
            List<Vector2Int> cells = new List<Vector2Int>();
            for (int y = 0; y < targetSize.y; y++)
            {
                for (int x = 0; x < targetSize.x; x++)
                {
                    if (x >= previousSize.x || y >= previousSize.y)
                    {
                        cells.Add(new Vector2Int(x, y));
                    }
                }
            }

            cells.Sort((a, b) =>
            {
                int distanceCompare = GetBoardExpansionWaveDistance(a, previousSize).CompareTo(GetBoardExpansionWaveDistance(b, previousSize));
                if (distanceCompare != 0)
                {
                    return distanceCompare;
                }

                int rowCompare = a.y.CompareTo(b.y);
                return rowCompare != 0 ? rowCompare : a.x.CompareTo(b.x);
            });

            return cells;
        }

        private static int GetBoardExpansionWaveDistance(Vector2Int cell, Vector2Int previousSize)
        {
            int dx = cell.x >= previousSize.x ? (cell.x - previousSize.x + 1) : 0;
            int dy = cell.y >= previousSize.y ? (cell.y - previousSize.y + 1) : 0;
            return dx + dy;
        }

        private IEnumerator DragonFeedReaction(float peakScale)
        {
            if (_dragonBodyRenderer != null && _dragonFeedSprite != null)
            {
                _dragonBodyRenderer.sprite = _dragonFeedSprite;
            }

            yield return AnimatePop(_dragonBodyTransform, _dragonBodyBaseScale, peakScale);

            float holdTime = Mathf.Max(1.8f, dragonFeedSpriteDuration - 0.2f);
            yield return new WaitForSeconds(holdTime);

            if (_dragonBodyRenderer != null && _dragonIdleSprite != null)
            {
                _dragonBodyRenderer.sprite = _dragonIdleSprite;
            }

            _dragonFeedRoutine = null;
        }

        private void RefreshDragonFeedPreview()
        {
            bool shouldPreview = _isDragging && _dragItem != null && IsFeedableToDragon(_dragItem.definition);
            if (_dragonFeedPreviewActive == shouldPreview)
            {
                return;
            }

            _dragonFeedPreviewActive = shouldPreview;
            if (_dragonBodyRenderer == null || _dragonFeedRoutine != null)
            {
                return;
            }

            if (_dragonFeedPreviewActive && _dragonCravingSprite != null)
            {
                _dragonBodyRenderer.sprite = _dragonCravingSprite;
            }
            else if (_dragonIdleSprite != null)
            {
                _dragonBodyRenderer.sprite = _dragonIdleSprite;
            }
        }

        // Animate the XP fill in stages so level-ups feel like the bar completes, rolls over, and keeps going.
        private void NormalizeDragonProgress()
        {
            _dragonLevel = Mathf.Max(1, _dragonLevel);
            _dragonXp = Mathf.Max(0, _dragonXp);

            int safety = 0;
            while (_dragonXp >= GetDragonXpToNextLevel(_dragonLevel) && safety < 64)
            {
                _dragonXp -= GetDragonXpToNextLevel(_dragonLevel);
                _dragonLevel++;
                safety++;
            }
        }

        private void RefreshDragonProgress(bool immediate = false)
        {
            NormalizeDragonProgress();

            int targetLevel = _dragonLevel;
            int targetXp = _dragonXp;

            if (_dragonBarFillRenderer == null)
            {
                SetDragonLevelTexts(targetLevel);
                _dragonProgressVisualLevel = targetLevel;
                _dragonProgressVisualXp = targetXp;
                _dragonProgressInitialized = true;
                _dragonProgressTargetLevel = targetLevel;
                _dragonProgressTargetXp = targetXp;
                return;
            }

            if (immediate || !_dragonProgressInitialized)
            {
                if (_dragonProgressRoutine != null)
                {
                    StopCoroutine(_dragonProgressRoutine);
                    _dragonProgressRoutine = null;
                }

                ApplyDragonProgressVisual(targetLevel, targetXp, 1f, DragonBarFillColor);
                _dragonProgressInitialized = true;
                _dragonProgressTargetLevel = targetLevel;
                _dragonProgressTargetXp = targetXp;
                return;
            }

            if (_dragonProgressTargetLevel == targetLevel && _dragonProgressTargetXp == targetXp)
            {
                return;
            }

            _dragonProgressTargetLevel = targetLevel;
            _dragonProgressTargetXp = targetXp;

            if (_dragonProgressRoutine != null)
            {
                StopCoroutine(_dragonProgressRoutine);
            }

            _dragonProgressRoutine = StartCoroutine(AnimateDragonProgressToTarget(targetLevel, targetXp));
        }

        private IEnumerator AnimateDragonProgressToTarget(int targetLevel, int targetXp)
        {
            int visualLevel = Mathf.Max(1, _dragonProgressVisualLevel);
            float visualXp = Mathf.Max(0f, _dragonProgressVisualXp);

            while (visualLevel < targetLevel)
            {
                int requiredBeforeLevelUp = GetDragonXpToNextLevel(visualLevel);
                float startFill = requiredBeforeLevelUp > 0 ? Mathf.Clamp01(visualXp / requiredBeforeLevelUp) : 0f;

                yield return AnimateDragonFill(startFill, 1f, 0.12f, 0.22f, DragonBarLevelUpColor);

                visualLevel++;
                SetDragonLevelTexts(visualLevel);
                _dragonProgressVisualXp = GetDragonXpToNextLevel(visualLevel);

                yield return AnimateDragonFill(1f, 0f, 0.09f, 0.28f, DragonBarLevelUpColor);

                visualXp = 0f;
                ApplyDragonProgressVisual(visualLevel, visualXp, 1f, DragonBarFillColor);
                yield return new WaitForSecondsRealtime(0.04f);
            }

            int required = GetDragonXpToNextLevel(targetLevel);
            float currentFill = required > 0 ? Mathf.Clamp01(visualXp / required) : 0f;
            float targetFill = required > 0 ? Mathf.Clamp01(targetXp / (float)required) : 0f;

            yield return AnimateDragonFill(currentFill, targetFill, 0.16f, 0.18f, DragonBarGainColor);
            ApplyDragonProgressVisual(targetLevel, targetXp, 1f, DragonBarFillColor);
            _dragonProgressRoutine = null;
        }

        private IEnumerator AnimateDragonFill(float startFill, float targetFill, float smoothTime, float pulseStrength, Color accentColor)
        {
            float currentFill = Mathf.Clamp01(startFill);
            float velocity = 0f;
            float elapsed = 0f;
            float duration = Mathf.Max(0.14f, smoothTime * 3.2f);
            int required = GetDragonXpToNextLevel(_dragonProgressVisualLevel);

            while (elapsed < duration)
            {
                elapsed += Time.unscaledDeltaTime;
                currentFill = Mathf.SmoothDamp(currentFill, targetFill, ref velocity, smoothTime, Mathf.Infinity, Time.unscaledDeltaTime);

                float progress = Mathf.Clamp01(elapsed / duration);
                float emphasis = Mathf.Sin(progress * Mathf.PI);
                float heightScale = 1f + (emphasis * pulseStrength);
                Color fillColor = Color.Lerp(DragonBarFillColor, accentColor, emphasis);

                ApplyDragonBarFill(currentFill, heightScale, fillColor);
                _dragonProgressVisualXp = required > 0 ? currentFill * required : 0f;

                if (progress > 0.65f && Mathf.Abs(currentFill - targetFill) <= 0.001f && Mathf.Abs(velocity) <= 0.001f)
                {
                    break;
                }

                yield return null;
            }

            ApplyDragonBarFill(targetFill, 1f, DragonBarFillColor);
            _dragonProgressVisualXp = required > 0 ? targetFill * required : 0f;
        }

        private void ApplyDragonProgressVisual(int level, float xp, float heightScale, Color fillColor)
        {
            _dragonProgressVisualLevel = Mathf.Max(1, level);
            _dragonProgressVisualXp = Mathf.Max(0f, xp);
            SetDragonLevelTexts(_dragonProgressVisualLevel);

            int required = GetDragonXpToNextLevel(_dragonProgressVisualLevel);
            float fill = required > 0 ? Mathf.Clamp01(_dragonProgressVisualXp / required) : 0f;
            ApplyDragonBarFill(fill, heightScale, fillColor);
        }

        private void ApplyDragonBarFill(float fill, float heightScale, Color fillColor)
        {
            if (_dragonBarTrackRenderer == null)
            {
                return;
            }

            float fill01 = Mathf.Clamp01(fill);
            float insetX = Mathf.Max(cellSize * 0.045f, _dragonBarHeight * 0.18f);
            float availableWidth = Mathf.Max(0.01f, _dragonBarWidth - (insetX * 2f));
            float width = availableWidth * fill01;
            float fillHeight = Mathf.Max(0.01f, _dragonBarHeight * 0.68f * Mathf.Max(0.85f, heightScale));
            float leftAnchorX = (-_dragonBarWidth * 0.5f) + insetX;
            float capWidth = fillHeight;
            float miniThreshold = capWidth * 1.05f;
            bool hasFill = width > 0.0001f;

            if (_dragonBarFillMiniRenderer != null)
            {
                _dragonBarFillMiniRenderer.enabled = false;
            }

            if (_dragonBarFillCapRenderer != null)
            {
                _dragonBarFillCapRenderer.enabled = false;
            }

            if (_dragonBarFillRenderer != null)
            {
                _dragonBarFillRenderer.enabled = false;
            }

            if (_dragonBarFillBodyRenderer != null)
            {
                _dragonBarFillBodyRenderer.enabled = false;
            }

            if (_dragonBarHighlightRenderer != null)
            {
                _dragonBarHighlightRenderer.enabled = false;
            }

            if (_dragonBarEdgeRenderer != null)
            {
                _dragonBarEdgeRenderer.enabled = false;
            }

            if (!hasFill)
            {
                return;
            }

            if (width <= miniThreshold)
            {
                if (_dragonBarFillMiniRenderer != null)
                {
                    _dragonBarFillMiniRenderer.color = fillColor;
                    _dragonBarFillMiniRenderer.enabled = true;
                    SetDragonBarRendererSize(_dragonBarFillMiniRenderer, new Vector2(width, fillHeight));
                    _dragonBarFillMiniRenderer.transform.localPosition = new Vector3(leftAnchorX + (width * 0.5f), _dragonBarY, 0f);
                }
            }
            else
            {
                float bodyWidth = Mathf.Max(0.01f, width - (capWidth * 0.5f));
                float bodyCenterX = leftAnchorX + (capWidth * 0.5f) + (bodyWidth * 0.5f);

                if (_dragonBarFillCapRenderer != null)
                {
                    _dragonBarFillCapRenderer.color = fillColor;
                    _dragonBarFillCapRenderer.enabled = true;
                    SetDragonBarRendererSize(_dragonBarFillCapRenderer, new Vector2(capWidth, fillHeight));
                    _dragonBarFillCapRenderer.transform.localPosition = new Vector3(leftAnchorX + (capWidth * 0.5f), _dragonBarY, 0f);
                }

                if (_dragonBarFillRenderer != null)
                {
                    _dragonBarFillRenderer.color = fillColor;
                    _dragonBarFillRenderer.enabled = true;
                    SetDragonBarRendererSize(_dragonBarFillRenderer, new Vector2(bodyWidth, fillHeight));
                    _dragonBarFillRenderer.transform.localPosition = new Vector3(bodyCenterX, _dragonBarY, 0f);
                }

                if (_dragonBarFillBodyRenderer != null)
                {
                    float innerBandWidth = Mathf.Max(0.01f, bodyWidth - (fillHeight * 0.12f));
                    float innerBandHeight = Mathf.Max(0.01f, fillHeight * 0.58f);
                    _dragonBarFillBodyRenderer.color = Color.Lerp(fillColor, Color.white, 0.14f);
                    _dragonBarFillBodyRenderer.enabled = innerBandWidth > 0.02f;
                    if (_dragonBarFillBodyRenderer.enabled)
                    {
                        SetDragonBarRendererSize(_dragonBarFillBodyRenderer, new Vector2(innerBandWidth, innerBandHeight));
                        _dragonBarFillBodyRenderer.transform.localPosition = new Vector3(
                            bodyCenterX + (fillHeight * 0.02f),
                            _dragonBarY + (fillHeight * 0.08f),
                            0f);
                    }
                }
            }

            if (_dragonBarHighlightRenderer != null)
            {
                float highlightWidth = Mathf.Max(0.01f, width - (fillHeight * 0.55f));
                float highlightHeight = Mathf.Max(0.01f, fillHeight * 0.18f);
                _dragonBarHighlightRenderer.color = Color.Lerp(DragonBarHighlightColor, fillColor, 0.16f);
                _dragonBarHighlightRenderer.enabled = highlightWidth > 0.04f;
                if (_dragonBarHighlightRenderer.enabled)
                {
                    SetDragonBarRendererSize(_dragonBarHighlightRenderer, new Vector2(highlightWidth, highlightHeight));
                    _dragonBarHighlightRenderer.transform.localPosition = new Vector3(
                        leftAnchorX + (fillHeight * 0.3f) + (highlightWidth * 0.5f),
                        _dragonBarY + (fillHeight * 0.18f),
                        0f);
                }
            }

            if (_dragonBarEdgeRenderer != null)
            {
                float edgeWidth = Mathf.Min(width, Mathf.Max(cellSize * 0.03f, fillHeight * 0.22f));
                float edgeHeight = Mathf.Max(0.01f, fillHeight * 0.9f);
                _dragonBarEdgeRenderer.color = Color.Lerp(DragonBarEdgeColor, fillColor, 0.08f);
                _dragonBarEdgeRenderer.enabled = width > Mathf.Max(edgeWidth, miniThreshold);
                if (_dragonBarEdgeRenderer.enabled)
                {
                    SetDragonBarRendererSize(_dragonBarEdgeRenderer, new Vector2(edgeWidth, edgeHeight));
                    _dragonBarEdgeRenderer.transform.localPosition = new Vector3(
                        leftAnchorX + width - (edgeWidth * 0.5f),
                        _dragonBarY,
                        0f);
                }
            }
        }

        private void SetDragonLevelTexts(int level)
        {
            string text = $"Lv {Mathf.Max(1, level)}";

            if (_dragonLevelText != null)
            {
                _dragonLevelText.text = text;
            }

            for (int i = 0; i < _dragonLevelTexts.Count; i++)
            {
                if (_dragonLevelTexts[i] != null)
                {
                    _dragonLevelTexts[i].text = text;
                }
            }

            _dragonProgressVisualLevel = Mathf.Max(1, level);
        }

        private ItemInstance CreateItem(string definitionId, Vector2Int cell, bool animate)
        {
            if (!IsCellValid(cell) || _grid[cell.x, cell.y] != null)
            {
                return null;
            }

            if (!_definitions.TryGetValue(definitionId, out ItemDefinition definition))
            {
                return null;
            }

            GameObject go = new GameObject($"Item_{definition.id}_{cell.x}_{cell.y}");
            go.transform.SetParent(_itemRoot);
            go.transform.position = CellToWorld(cell);
            go.transform.localScale = Vector3.one;

            GameObject visualPivotObject = new GameObject("VisualPivot");
            visualPivotObject.transform.SetParent(go.transform);
            visualPivotObject.transform.localPosition = Vector3.zero;
            visualPivotObject.transform.localRotation = Quaternion.identity;
            visualPivotObject.transform.localScale = Vector3.one;

            GameObject visualRootObject = new GameObject("Visual");
            visualRootObject.transform.SetParent(visualPivotObject.transform);
            visualRootObject.transform.localPosition = Vector3.zero;
            visualRootObject.transform.localRotation = Quaternion.identity;
            visualRootObject.transform.localScale = Vector3.one;

            SpriteRenderer sprite = visualRootObject.AddComponent<SpriteRenderer>();
            bool hasSpriteArt = TryLoadItemSprite(definition, out Sprite artSprite);
            sprite.sprite = hasSpriteArt ? artSprite : _solidSprite;
            sprite.color = hasSpriteArt ? Color.white : definition.color;
            sprite.sortingOrder = 20;

            Vector3 baseScale = hasSpriteArt
                ? FitSpriteToSize(artSprite, GetItemTargetSize(definition))
                : Vector3.one * (cellSize * ItemCellFill * definition.visualScale);
            go.transform.localScale = baseScale;
            visualPivotObject.transform.localPosition = GetItemVisualPivotLocalPosition(definition, artSprite, baseScale);
            visualRootObject.transform.localPosition = GetItemVisualRootLocalPosition(definition, artSprite, baseScale);

            GameObject shadowObject = new GameObject("Shadow");
            shadowObject.transform.SetParent(go.transform);
            shadowObject.transform.localPosition = GetItemShadowLocalPosition(definition, baseScale);
            shadowObject.transform.localScale = GetItemShadowLocalScale(definition, baseScale);
            SpriteRenderer shadow = shadowObject.AddComponent<SpriteRenderer>();
            shadow.sprite = _itemShadowSprite != null ? _itemShadowSprite : _mergePreviewSprite;
            shadow.color = ItemShadowColor;
            shadow.sortingOrder = 18;

            GameObject frameObj = new GameObject("Selection");
            frameObj.transform.SetParent(go.transform);
            frameObj.transform.localPosition = Vector3.zero;
            frameObj.transform.localScale = Vector3.one * 1.16f;
            SpriteRenderer frame = frameObj.AddComponent<SpriteRenderer>();
            frame.sprite = _frameSprite;
            frame.color = new Color(1f, 0.95f, 0.35f, 0.95f);
            frame.sortingOrder = 21;
            frame.enabled = false;

            GameObject mergeHintObj = new GameObject("MergeHint");
            mergeHintObj.transform.SetParent(go.transform);
            Vector3 mergeHintBaseLocalScale = Vector3.one * ((cellSize * 0.74f) / Mathf.Max(0.0001f, baseScale.x));
            Vector3 mergeHintBaseLocalPosition = new Vector3(0f, (-cellSize * 0.08f) / Mathf.Max(0.0001f, baseScale.y), 0f);
            mergeHintObj.transform.localPosition = mergeHintBaseLocalPosition;
            mergeHintObj.transform.localScale = mergeHintBaseLocalScale;
            SpriteRenderer mergeHint = mergeHintObj.AddComponent<SpriteRenderer>();
            mergeHint.sprite = _mergePreviewSprite != null ? _mergePreviewSprite : _solidSprite;
            mergeHint.color = MergePreviewColor;
            mergeHint.sortingOrder = 19;
            mergeHint.enabled = false;

            GameObject labelObj = new GameObject("Label");
            labelObj.transform.SetParent(visualRootObject.transform);
            labelObj.transform.localPosition = Vector3.zero;
            TextMesh text = labelObj.AddComponent<TextMesh>();
            text.text = hasSpriteArt ? string.Empty : definition.shortLabel;
            text.anchor = TextAnchor.MiddleCenter;
            text.alignment = TextAlignment.Center;
            text.fontSize = 80;
            text.characterSize = 0.08f;
            text.color = new Color(0.11f, 0.12f, 0.16f, 1f);
            MeshRenderer label = labelObj.GetComponent<MeshRenderer>();
            if (label != null)
            {
                label.sortingOrder = 22;
            }

            ItemInstance item = new ItemInstance
            {
                definition = definition,
                cell = cell,
                transform = go.transform,
                visualPivot = visualPivotObject.transform,
                visualRoot = visualRootObject.transform,
                sprite = sprite,
                shadow = shadow,
                frame = frame,
                mergeHint = mergeHint,
                label = label,
                baseScale = baseScale,
                visualBaseLocalScale = Vector3.one,
                visualPivotBaseLocalPosition = visualPivotObject.transform.localPosition,
                visualPivotBaseLocalRotation = visualPivotObject.transform.localRotation,
                visualBaseLocalPosition = visualRootObject.transform.localPosition,
                mergeHintBaseLocalScale = mergeHintBaseLocalScale,
                mergeHintBaseLocalPosition = mergeHintBaseLocalPosition,
                idleMotionOffset = Random.Range(0f, Mathf.PI * 2f)
            };

            _grid[cell.x, cell.y] = item;
            _items.Add(item);
            UpdateQuestMilestonesForItemDefinition(definition);
            RefreshItemSorting(item);

            if (animate)
            {
                StartCoroutine(AnimatePop(item.transform, item.baseScale, 1.18f));
            }

            return item;
        }

        private bool TryLoadItemSprite(ItemDefinition definition, out Sprite sprite)
        {
            sprite = null;
            if (definition == null || string.IsNullOrWhiteSpace(definition.spriteResource))
            {
                return false;
            }

            if (_spriteCache.TryGetValue(definition.spriteResource, out Sprite cached))
            {
                sprite = cached;
                return sprite != null;
            }

            sprite = Resources.Load<Sprite>($"Farmerger/Items/{definition.spriteResource}");
            _spriteCache[definition.spriteResource] = sprite;
            return sprite != null;
        }

        private bool TryLoadDragonSprite(out Sprite sprite)
        {
            return TryLoadUiSprite(dragonSpriteResource, out sprite);
        }

        private bool TryLoadUiSprite(string resourceName, out Sprite sprite)
        {
            sprite = null;
            if (string.IsNullOrWhiteSpace(resourceName))
            {
                return false;
            }

            if (_uiSpriteCache.TryGetValue(resourceName, out Sprite cached))
            {
                sprite = cached;
                return sprite != null;
            }

            sprite = Resources.Load<Sprite>($"Farmerger/UI/{resourceName}");
            _uiSpriteCache[resourceName] = sprite;
            return sprite != null;
        }

        private static Vector3 FitSpriteToSize(Sprite sprite, Vector2 targetSize)
        {
            if (sprite == null)
            {
                return Vector3.one;
            }

            Vector2 sourceSize = sprite.bounds.size;
            if (sourceSize.x <= 0.0001f || sourceSize.y <= 0.0001f)
            {
                return Vector3.one;
            }

            float uniformScale = Mathf.Min(targetSize.x / sourceSize.x, targetSize.y / sourceSize.y);
            return Vector3.one * uniformScale;
        }

        private Vector2 GetItemTargetSize(ItemDefinition definition)
        {
            float width = cellSize * ItemCellFill * Mathf.Max(0.1f, definition != null ? definition.visualScale : 1f);
            float height = width * Mathf.Max(0.1f, definition != null ? definition.visualHeightScale : 1f);
            return new Vector2(width, height);
        }

        private Vector3 GetItemVisualPivotLocalPosition(ItemDefinition definition, Sprite sprite, Vector3 baseScale)
        {
            if (definition == null || !definition.alignToCellBottom)
            {
                return Vector3.zero;
            }

            float desiredBottom = (-cellSize * 0.5f) + (definition.visualBottomInsetCells * cellSize);
            float localY = desiredBottom / Mathf.Max(0.0001f, baseScale.y);
            return new Vector3(0f, localY, 0f);
        }

        private Vector3 GetItemVisualRootLocalPosition(ItemDefinition definition, Sprite sprite, Vector3 baseScale)
        {
            if (definition == null || !definition.alignToCellBottom)
            {
                return Vector3.zero;
            }

            float renderedHeight = sprite != null
                ? sprite.bounds.size.y * baseScale.y
                : cellSize * ItemCellFill * Mathf.Max(0.1f, definition.visualScale) * Mathf.Max(0.1f, definition.visualHeightScale);
            float localHeight = renderedHeight / Mathf.Max(0.0001f, baseScale.y);
            return new Vector3(0f, localHeight * 0.5f, 0f);
        }

        private Vector3 GetItemShadowLocalPosition(ItemDefinition definition, Vector3 baseScale)
        {
            float y = (-cellSize * 0.36f) / Mathf.Max(0.0001f, baseScale.y);
            if (definition != null && definition.alignToCellBottom)
            {
                y += (definition.visualBottomInsetCells * cellSize * 0.32f) / Mathf.Max(0.0001f, baseScale.y);
            }

            return new Vector3(0f, y, 0f);
        }

        private Vector3 GetItemShadowLocalScale(ItemDefinition definition, Vector3 baseScale)
        {
            float itemScale = Mathf.Max(0.1f, definition != null ? definition.visualScale : 1f);
            float width = cellSize * Mathf.Lerp(0.38f, 0.62f, Mathf.Clamp01(itemScale - 0.3f));
            float height = cellSize * 0.16f;
            return new Vector3(
                width / Mathf.Max(0.0001f, baseScale.x),
                height / Mathf.Max(0.0001f, baseScale.y),
                1f);
        }

        private int GetItemSortingBaseOrder(Vector2Int cell)
        {
            return 12 + ((rows - 1 - Mathf.Clamp(cell.y, 0, Mathf.Max(0, rows - 1))) * 3);
        }

        private void RefreshItemSorting(ItemInstance item)
        {
            if (item == null)
            {
                return;
            }

            int baseOrder = GetItemSortingBaseOrder(item.cell);
            if (item == _selected)
            {
                baseOrder += SelectedItemSortingBoost;
            }

            if (item.sprite != null)
            {
                item.sprite.sortingOrder = baseOrder;
            }

            if (item.shadow != null)
            {
                item.shadow.sortingOrder = Mathf.Max(3, baseOrder - 2);
            }

            if (item.mergeHint != null)
            {
                item.mergeHint.sortingOrder = Mathf.Max(2, baseOrder - 1);
            }

            if (item.frame != null)
            {
                item.frame.sortingOrder = baseOrder + 1;
            }

            if (item.label != null)
            {
                item.label.sortingOrder = baseOrder + 2;
            }
        }

        private void RefreshAllItemSorting()
        {
            for (int i = 0; i < _items.Count; i++)
            {
                RefreshItemSorting(_items[i]);
            }
        }

        private void SetDraggedSorting(ItemInstance item)
        {
            if (item == null)
            {
                return;
            }

            if (item.sprite != null)
            {
                item.sprite.sortingOrder = 60;
            }

            if (item.shadow != null)
            {
                item.shadow.sortingOrder = 58;
            }

            if (item.frame != null)
            {
                item.frame.sortingOrder = 61;
            }

            if (item.label != null)
            {
                item.label.sortingOrder = 62;
            }
        }

        private void CreateOutlinedTextMesh(Transform parent, string value, int fontSize, float characterSize, Color mainColor, Color outlineColor, float outlineOffset, int sortingOrder)
        {
            CreateOutlinedTextMeshes(
                parent,
                value,
                fontSize,
                characterSize,
                mainColor,
                outlineColor,
                outlineOffset,
                sortingOrder,
                TextAnchor.MiddleCenter,
                TextAlignment.Center,
                FontStyle.Normal);
        }

        private List<TextMesh> CreateOutlinedTextMeshes(Transform parent, string value, int fontSize, float characterSize, Color mainColor, Color outlineColor, float outlineOffset, int sortingOrder, TextAnchor anchor, TextAlignment alignment, FontStyle fontStyle)
        {
            List<TextMesh> texts = new List<TextMesh>(9);
            Vector3[] offsets =
            {
                new Vector3(-outlineOffset, 0f, 0f),
                new Vector3(outlineOffset, 0f, 0f),
                new Vector3(0f, -outlineOffset, 0f),
                new Vector3(0f, outlineOffset, 0f),
                new Vector3(-outlineOffset, -outlineOffset, 0f),
                new Vector3(-outlineOffset, outlineOffset, 0f),
                new Vector3(outlineOffset, -outlineOffset, 0f),
                new Vector3(outlineOffset, outlineOffset, 0f)
            };

            for (int i = 0; i < offsets.Length; i++)
            {
                GameObject outline = new GameObject($"Outline_{i}");
                outline.transform.SetParent(parent);
                outline.transform.localPosition = offsets[i];

                TextMesh outlineText = outline.AddComponent<TextMesh>();
                outlineText.text = value;
                outlineText.anchor = anchor;
                outlineText.alignment = alignment;
                outlineText.fontSize = fontSize;
                outlineText.fontStyle = fontStyle;
                outlineText.characterSize = characterSize;
                outlineText.color = outlineColor;
                texts.Add(outlineText);

                MeshRenderer outlineMesh = outline.GetComponent<MeshRenderer>();
                if (outlineMesh != null)
                {
                    outlineMesh.sortingOrder = sortingOrder - 1;
                }
            }

            TextMesh mainText = parent.gameObject.AddComponent<TextMesh>();
            mainText.text = value;
            mainText.anchor = anchor;
            mainText.alignment = alignment;
            mainText.fontSize = fontSize;
            mainText.fontStyle = fontStyle;
            mainText.characterSize = characterSize;
            mainText.color = mainColor;
            texts.Add(mainText);

            MeshRenderer mainMesh = parent.GetComponent<MeshRenderer>();
            if (mainMesh != null)
            {
                mainMesh.sortingOrder = sortingOrder;
            }

            return texts;
        }

        private Vector2 GetDragonRenderSize()
        {
            return dragonWorldSize * DragonVisualScale;
        }

        private Vector2 GetDisplayedDragonRenderSize()
        {
            return GetDragonRenderSize() * DragonBlockScale;
        }

        private static Vector2Int GetBoardSizeForDragonLevel(int level)
        {
            switch (Mathf.Max(1, level))
            {
                case 1:
                    return new Vector2Int(3, 4);
                case 2:
                    return new Vector2Int(3, 5);
                case 3:
                    return new Vector2Int(4, 5);
                case 4:
                    return new Vector2Int(4, 6);
                case 5:
                    return new Vector2Int(5, 6);
                default:
                    return new Vector2Int(5, 7);
            }
        }

        private int CountRestorableItems(SaveData save)
        {
            if (save == null || save.items == null)
            {
                return 0;
            }

            int count = 0;
            for (int i = 0; i < save.items.Count; i++)
            {
                ItemSaveData item = save.items[i];
                if (item != null && !string.IsNullOrEmpty(item.id) && _definitions.ContainsKey(item.id))
                {
                    count++;
                }
            }

            return count;
        }

        private bool TryApplyBoardSizeForDragonLevel(bool allowShrink)
        {
            return TryResizeBoard(GetBoardSizeForDragonLevel(_dragonLevel), allowShrink);
        }

        private bool TryResizeBoard(Vector2Int targetSize, bool allowShrink)
        {
            int targetColumns = Mathf.Max(1, targetSize.x);
            int targetRows = Mathf.Max(1, targetSize.y);

            if (!allowShrink)
            {
                targetColumns = Mathf.Max(columns, targetColumns);
                targetRows = Mathf.Max(rows, targetRows);
            }

            if (targetColumns == columns && targetRows == rows)
            {
                return false;
            }

            if (_items.Count > targetColumns * targetRows)
            {
                return false;
            }

            ItemInstance[,] resizedGrid = new ItemInstance[targetColumns, targetRows];
            List<ItemInstance> deferredItems = new List<ItemInstance>();

            for (int i = 0; i < _items.Count; i++)
            {
                ItemInstance item = _items[i];
                if (item == null)
                {
                    continue;
                }

                if (item.cell.x >= 0 && item.cell.x < targetColumns && item.cell.y >= 0 && item.cell.y < targetRows && resizedGrid[item.cell.x, item.cell.y] == null)
                {
                    resizedGrid[item.cell.x, item.cell.y] = item;
                }
                else
                {
                    deferredItems.Add(item);
                }
            }

            for (int i = 0; i < deferredItems.Count; i++)
            {
                if (!TryFindFirstEmptyCell(resizedGrid, targetColumns, targetRows, out Vector2Int fallbackCell))
                {
                    return false;
                }

                deferredItems[i].cell = fallbackCell;
                resizedGrid[fallbackCell.x, fallbackCell.y] = deferredItems[i];
            }

            columns = targetColumns;
            rows = targetRows;
            _grid = resizedGrid;

            RefreshBoardLayout();
            return true;
        }

        private void RefreshBoardLayout()
        {
            ConfigureCamera();
            BuildBackground();
            SyncBoardCellViews(true);
            RefreshItemLayout();
            RefreshDragonLayout();
            UpdateSelectionVisuals();
            RefreshHud();
        }

        private void RebuildBoardVisuals()
        {
            SyncBoardCellViews(true);
        }

        private void RefreshItemLayout()
        {
            for (int i = 0; i < _items.Count; i++)
            {
                ItemInstance item = _items[i];
                if (item == null || item.transform == null)
                {
                    continue;
                }

                item.transform.position = CellToWorld(item.cell);
            }
        }

        private void RefreshDragonLayout()
        {
            if (_dragonRoot == null)
            {
                return;
            }

            _dragonBasePos = GetDragonBasePosition(columns, rows);
            _dragonRoot.position = _dragonBasePos;
        }

        private Vector3 GetDragonBasePosition(int boardColumns, int boardRows)
        {
            Vector2 origin = GetBoardOrigin(boardColumns, boardRows);
            float boardTop = origin.y + ((boardRows - 1) * GetBoardRowStep());
            return new Vector3(
                boardCenter.x,
                boardTop + (cellSize * (1.45f + DragonLiftCells + DragonBlockUpwardShiftCells)) + ScreenPixelsToWorldY(DragonBlockScreenLiftPixels),
                0f);
        }

        private static bool TryFindFirstEmptyCell(ItemInstance[,] gridState, int gridColumns, int gridRows, out Vector2Int cell)
        {
            for (int y = 0; y < gridRows; y++)
            {
                for (int x = 0; x < gridColumns; x++)
                {
                    if (gridState[x, y] == null)
                    {
                        cell = new Vector2Int(x, y);
                        return true;
                    }
                }
            }

            cell = new Vector2Int(-1, -1);
            return false;
        }

        private static Vector3 FillSpriteToSize(Sprite sprite, Vector2 targetSize)
        {
            if (sprite == null)
            {
                return Vector3.one;
            }

            Vector2 sourceSize = sprite.bounds.size;
            if (sourceSize.x <= 0.0001f || sourceSize.y <= 0.0001f)
            {
                return Vector3.one;
            }

            float uniformScale = Mathf.Max(targetSize.x / sourceSize.x, targetSize.y / sourceSize.y);
            return Vector3.one * uniformScale;
        }

        private SpriteRenderer CreateDragonBarRenderer(string name, Transform parent, Vector3 localPosition, Vector2 size, Color color, int sortingOrder, Sprite spriteOverride = null, bool preferSliced = true)
        {
            GameObject go = new GameObject(name);
            go.transform.SetParent(parent);
            go.transform.localPosition = localPosition;
            go.transform.localScale = Vector3.one;

            SpriteRenderer renderer = go.AddComponent<SpriteRenderer>();
            renderer.sprite = spriteOverride != null ? spriteOverride : (_dragonBarSprite != null ? _dragonBarSprite : (_roundedPanelSprite != null ? _roundedPanelSprite : _solidSprite));
            renderer.color = color;
            renderer.sortingOrder = sortingOrder;

            bool useSliced = preferSliced && renderer.sprite != null && renderer.sprite.border.sqrMagnitude > 0.0001f;
            if (useSliced)
            {
                renderer.drawMode = SpriteDrawMode.Sliced;
                renderer.size = size;
            }
            else
            {
                renderer.drawMode = SpriteDrawMode.Simple;
                go.transform.localScale = new Vector3(size.x, size.y, 1f);
            }

            return renderer;
        }

        private static void SetDragonBarRendererSize(SpriteRenderer renderer, Vector2 size)
        {
            if (renderer == null)
            {
                return;
            }

            if (renderer.drawMode == SpriteDrawMode.Sliced || renderer.drawMode == SpriteDrawMode.Tiled)
            {
                renderer.size = size;
            }
            else
            {
                renderer.transform.localScale = new Vector3(size.x, size.y, 1f);
            }
        }

        private void RemoveItem(ItemInstance item)
        {
            if (item == null)
            {
                return;
            }

            if (IsCellValid(item.cell) && _grid[item.cell.x, item.cell.y] == item)
            {
                _grid[item.cell.x, item.cell.y] = null;
            }

            _items.Remove(item);
            if (_selected == item)
            {
                _selected = null;
            }

            if (item.transform != null)
            {
                Destroy(item.transform.gameObject);
            }
        }

        private void ClearBoard()
        {
            for (int i = _items.Count - 1; i >= 0; i--)
            {
                ItemInstance item = _items[i];
                if (item != null && item.transform != null)
                {
                    Destroy(item.transform.gameObject);
                }
            }

            _items.Clear();
            _selected = null;
            _pointerDownItem = null;
            _dragItem = null;
            _isDragging = false;

            for (int y = 0; y < rows; y++)
            {
                for (int x = 0; x < columns; x++)
                {
                    _grid[x, y] = null;
                }
            }
        }

        private void MoveItem(ItemInstance item, Vector2Int targetCell, bool animate)
        {
            if (item == null || !IsCellValid(targetCell))
            {
                return;
            }

            _grid[item.cell.x, item.cell.y] = null;
            _grid[targetCell.x, targetCell.y] = item;
            item.cell = targetCell;
            RefreshItemSorting(item);

            if (animate)
            {
                StartCoroutine(AnimateMoveToCell(item, targetCell, 0.12f));
            }
            else
            {
                item.transform.position = CellToWorld(targetCell);
                item.transform.localScale = item.baseScale;
            }

            UpdateSelectionVisuals();
        }

        private void SwapItems(ItemInstance a, ItemInstance b)
        {
            Vector2Int aCell = a.cell;
            Vector2Int bCell = b.cell;

            _grid[aCell.x, aCell.y] = b;
            _grid[bCell.x, bCell.y] = a;
            a.cell = bCell;
            b.cell = aCell;
            RefreshItemSorting(a);
            RefreshItemSorting(b);
            UpdateSelectionVisuals();

            StartCoroutine(AnimateMoveToCell(a, a.cell, 0.12f));
            StartCoroutine(AnimateMoveToCell(b, b.cell, 0.12f));
            ShowFeedback("Swap", new Color(0.7f, 0.87f, 1f, 1f));
        }

        private IEnumerator AnimateMoveToCell(ItemInstance item, Vector2Int targetCell, float duration)
        {
            Vector3 start = item.transform.position;
            Vector3 end = CellToWorld(targetCell);
            Vector3 normalScale = item.baseScale;

            float t = 0f;
            while (t < duration)
            {
                t += Time.deltaTime;
                float p = Mathf.Clamp01(t / duration);
                float eased = 1f - Mathf.Pow(1f - p, 3f);
                item.transform.position = Vector3.Lerp(start, end, eased);
                item.transform.localScale = Vector3.Lerp(item.transform.localScale, normalScale, 0.32f);
                yield return null;
            }

            item.transform.position = end;
            item.transform.localScale = normalScale;
        }

        private IEnumerator AnimateSpawn(ItemInstance spawned, Vector3 fromWorld, Vector2Int targetCell)
        {
            spawned.transform.position = fromWorld;
            spawned.transform.localScale = spawned.baseScale * 0.55f;
            PlaySfx(_spawnRustleSfx, 1f);
            yield return AnimateMoveToCell(spawned, targetCell, 0.18f);
            FarmergerHaptics.PlaySpawnLanding();
            yield return AnimatePop(spawned.transform, spawned.baseScale, 1.2f);
        }

        private IEnumerator AnimatePop(Transform target, Vector3 baseScale, float peakMul)
        {
            float duration = 0.2f;
            float t = 0f;
            while (t < duration)
            {
                t += Time.deltaTime;
                float p = Mathf.Clamp01(t / duration);
                float curve = Mathf.Sin(p * Mathf.PI);
                target.localScale = Vector3.Lerp(baseScale, baseScale * peakMul, curve);
                yield return null;
            }

            target.localScale = baseScale;
        }

        private IEnumerator AnimateShake(Transform target, float duration, float amplitude)
        {
            Vector3 basePos = target.position;
            float t = 0f;
            while (t < duration)
            {
                t += Time.deltaTime;
                target.position = basePos + new Vector3(Mathf.Sin(t * 80f) * amplitude, 0f, 0f);
                yield return null;
            }

            target.position = basePos;
        }

        private void SelectItem(ItemInstance item)
        {
            _selected = item;
            UpdateSelectionVisuals();
            RefreshHud();
            SaveState();
        }

        private void UpdateSelectionVisuals()
        {
            RefreshAllItemSorting();

            for (int i = 0; i < _items.Count; i++)
            {
                ItemInstance item = _items[i];
                if (item == null || item.frame == null)
                {
                    continue;
                }

                item.frame.enabled = false;
                item.frame.transform.localScale = Vector3.one * 1.16f;
            }

            if (_cellSelectionRenderer == null)
            {
                return;
            }

            if (_selected == null)
            {
                _cellSelectionRenderer.enabled = false;
                return;
            }

            _cellSelectionRenderer.enabled = true;
            _cellSelectionRenderer.transform.position = CellToWorld(_selected.cell);
            _cellSelectionRenderer.transform.localScale = _cellSelectionBaseScale;
            _cellSelectionRenderer.sortingOrder = GetItemSortingBaseOrder(_selected.cell) + SelectedCellMarkerSortingOffset;
        }

        private void AnimateSelectionPulse()
        {
            if (_cellSelectionRenderer == null || !_cellSelectionRenderer.enabled)
            {
                return;
            }

            float pulse = 1f + (Mathf.Sin(Time.time * 8f) * 0.07f);
            _cellSelectionRenderer.transform.localScale = _cellSelectionBaseScale * pulse;
        }

        private void UpdateMergePreviewHints()
        {
            bool canPreviewMerge = !_busy && _isDragging && _dragItem != null && _dragItem.definition != null;
            float pulse = 1f + (Mathf.Sin(Time.time * 7.4f) * 0.08f);
            float alphaPulse = 0.74f + ((Mathf.Sin(Time.time * 6.3f) + 1f) * 0.08f);

            for (int i = 0; i < _items.Count; i++)
            {
                ItemInstance item = _items[i];
                if (item == null || item.mergeHint == null)
                {
                    continue;
                }

                bool shouldShow = false;
                if (canPreviewMerge && item != _dragItem)
                {
                    shouldShow = TryGetMergeResult(_dragItem.definition, item.definition, out _);
                }

                item.mergeHint.enabled = shouldShow;
                if (!shouldShow)
                {
                    continue;
                }

                item.mergeHint.transform.localPosition = item.mergeHintBaseLocalPosition;
                item.mergeHint.transform.localScale = item.mergeHintBaseLocalScale * pulse;
                Color color = MergePreviewColor;
                color.a = alphaPulse;
                item.mergeHint.color = color;
            }
        }

        private void RefreshHud()
        {
            if (_hud == null)
            {
                return;
            }

            RefreshDragonProgress();
            SetCurrencyBar(_hud.seeds, _seeds, GetSeedsCap());
            SetCurrencyBar(_hud.water, _water, GetWaterCap());
            SetCurrencyBar(_hud.fertilizer, _fertilizer, GetFertilizerCap());
            ClearHudStatCards();
            if (_selected == null)
            {
                _hud.title.text = "No selection";
                _hud.description.text = "Tap any object on the board.";
                _hud.stats.text = string.Empty;
                _hud.meta.text = string.Empty;
                SetSelectedInfoButtonVisible(false);
                SetHudGrowthBonus(0, false);
                RefreshBottomUi();
                return;
            }

            ItemDefinition def = _selected.definition;
            _hud.title.text = def.level > 0 ? $"{def.name} Lv {def.level}" : def.name;
            _hud.description.text = def.description;
            _hud.stats.text = string.Empty;
            _hud.meta.text = string.Empty;
            SetSelectedInfoButtonVisible(CanShowItemDetail(def));
            int statCardIndex = 0;
            if (def.type == ItemType.Generator)
            {
                if (_hud.statCards != null && statCardIndex < _hud.statCards.Length)
                {
                    SetHudStatCard(
                        _hud.statCards[statCardIndex++],
                        "Cost",
                        GetResourceUiSpriteResource(def.spawnCostResource),
                        GetResourceFallbackLabel(def.spawnCostResource),
                        $"-{def.spawnCost}",
                        new Color(0.58f, 0.24f, 0.3f, 0.97f),
                        new Color(1f, 0.9f, 0.86f, 1f));
                }

                _hud.meta.text = $"Drops: {GetGeneratorDropSummary(def)}";
                SetHudGrowthBonus(0, false);
            }
            else
            {
                int seedIncome = GetEffectiveSeedIncome(def);
                int waterIncome = GetEffectiveWaterIncome(def);
                if (seedIncome > 0 && _hud.statCards != null && statCardIndex < _hud.statCards.Length)
                {
                    SetHudStatCard(_hud.statCards[statCardIndex++], "Makes", "currency_seed_icon", "S", $"+{seedIncome}", new Color(0.25f, 0.5f, 0.3f, 0.97f), new Color(0.92f, 1f, 0.88f, 1f));
                }
                else if (waterIncome > 0 && _hud.statCards != null && statCardIndex < _hud.statCards.Length)
                {
                    SetHudStatCard(_hud.statCards[statCardIndex++], "Makes", "currency_water_icon", "W", $"+{waterIncome}", new Color(0.2f, 0.42f, 0.54f, 0.97f), new Color(0.88f, 0.97f, 1f, 1f));
                }

                if (IsCashOutResource(def))
                {
                    _hud.meta.text = $"Can be fed to the dragon for {GetResourceDisplayName(def.cashOutResource)}.";
                    if (_hud.statCards != null && statCardIndex < _hud.statCards.Length)
                    {
                        SetHudStatCard(
                            _hud.statCards[statCardIndex++],
                            "Feed",
                            GetResourceUiSpriteResource(def.cashOutResource),
                            GetResourceFallbackLabel(def.cashOutResource),
                            $"+{Mathf.Max(0, def.cashOutAmount)}",
                            new Color(0.36f, 0.48f, 0.2f, 0.97f),
                            new Color(0.96f, 1f, 0.9f, 1f));
                    }
                }
                else if (IsEnergyRestoreConsumable(def))
                {
                    _hud.description.text = def.level >= 3
                        ? "Feed to the dragon to restore resources."
                        : "Merge to improve efficiency or feed to the dragon.";
                    _hud.meta.text = $"Restores {GetResourceDisplayName(def.restoreResource)} when fed to the dragon.";
                    if (_hud.statCards != null && statCardIndex < _hud.statCards.Length)
                    {
                        SetHudStatCard(
                            _hud.statCards[statCardIndex++],
                            "Feed",
                            GetResourceUiSpriteResource(def.restoreResource),
                            GetResourceFallbackLabel(def.restoreResource),
                            FormatCompactCount(GetEnergyRestoreAmount(def)),
                            new Color(0.36f, 0.48f, 0.2f, 0.97f),
                            new Color(0.96f, 1f, 0.9f, 1f));
                    }
                }

                int feedPoints = GetDragonFeedPoints(def);
                if (feedPoints > 0 && _hud.statCards != null && statCardIndex < _hud.statCards.Length)
                {
                    SetHudStatCard(_hud.statCards[statCardIndex++], "Feed", "stat_feed_icon", "F", $"+{feedPoints}", new Color(0.36f, 0.48f, 0.2f, 0.97f), new Color(0.96f, 1f, 0.9f, 1f));
                }

                if (def.damage > 0 && _hud.statCards != null && statCardIndex < _hud.statCards.Length)
                {
                    SetHudStatCard(_hud.statCards[statCardIndex++], "Damage", "stat_damage_icon", "*", def.damage.ToString(CultureInfo.InvariantCulture), new Color(0.56f, 0.42f, 0.16f, 0.97f), new Color(1f, 0.95f, 0.84f, 1f));
                }

                SetHudGrowthBonus(0, false);
            }

            RefreshBottomUi();
        }

        private void SetCurrencyBar(CurrencyBarRefs bar, int current, int maximum)
        {
            if (bar == null || bar.value == null || bar.fill == null)
            {
                return;
            }

            int safeMaximum = Mathf.Max(1, maximum);
            float fill = Mathf.Clamp01(current / (float)safeMaximum);
            bar.value.text = FormatCompactCount(current);
            RectTransform fillRect = bar.fill.rectTransform;
            fillRect.anchorMax = new Vector2(fill, 1f);
            fillRect.offsetMin = Vector2.zero;
            fillRect.offsetMax = Vector2.zero;
        }

        private void PlayCurrencyBarGain(ResourceKind resourceKind, int oldValue, int newValue)
        {
            CurrencyBarRefs bar = GetCurrencyBarRefs(resourceKind);
            if (bar == null || bar.root == null || bar.fill == null)
            {
                return;
            }

            if (_currencyBarGainRoutine != null)
            {
                StopCoroutine(_currencyBarGainRoutine);
            }

            ResetCurrencyBarGainVisuals();
            _currencyBarGainRoutine = StartCoroutine(AnimateCurrencyBarGain(bar, oldValue, newValue, GetResourceCap(resourceKind), GetCurrencyBarFlashColor(resourceKind)));
        }

        private void ResetCurrencyBarGainVisuals()
        {
            ResetCurrencyBarGainVisual(_hud?.seeds);
            ResetCurrencyBarGainVisual(_hud?.water);
            ResetCurrencyBarGainVisual(_hud?.fertilizer);
        }

        private static void ResetCurrencyBarGainVisual(CurrencyBarRefs bar)
        {
            if (bar?.root != null)
            {
                bar.root.localScale = Vector3.one;
            }

            if (bar?.flash != null)
            {
                Color color = bar.flash.color;
                color.a = 0f;
                bar.flash.color = color;
            }
        }

        private CurrencyBarRefs GetCurrencyBarRefs(ResourceKind resourceKind)
        {
            if (_hud == null)
            {
                return null;
            }

            switch (resourceKind)
            {
                case ResourceKind.Seeds:
                    return _hud.seeds;
                case ResourceKind.Water:
                    return _hud.water;
                case ResourceKind.Fertilizer:
                    return _hud.fertilizer;
                default:
                    return null;
            }
        }

        private static Color GetCurrencyBarFlashColor(ResourceKind resourceKind)
        {
            switch (resourceKind)
            {
                case ResourceKind.Seeds:
                    return new Color(1f, 0.92f, 0.42f, 0.34f);
                case ResourceKind.Water:
                    return new Color(0.52f, 0.9f, 1f, 0.34f);
                case ResourceKind.Fertilizer:
                    return new Color(0.72f, 1f, 0.46f, 0.34f);
                default:
                    return new Color(1f, 1f, 1f, 0.28f);
            }
        }

        private IEnumerator AnimateCurrencyBarGain(CurrencyBarRefs bar, int oldValue, int newValue, int maximum, Color flashColor)
        {
            int safeMaximum = Mathf.Max(1, maximum);
            float startFill = Mathf.Clamp01(oldValue / (float)safeMaximum);
            float targetFill = Mathf.Clamp01(newValue / (float)safeMaximum);
            RectTransform fillRect = bar.fill.rectTransform;
            float duration = 0.38f;
            float t = 0f;

            while (t < duration)
            {
                t += Time.unscaledDeltaTime;
                float p = Mathf.Clamp01(t / duration);
                float eased = 1f - Mathf.Pow(1f - p, 3f);
                float bounce = Mathf.Sin(p * Mathf.PI);
                fillRect.anchorMax = new Vector2(Mathf.Lerp(startFill, targetFill, eased), 1f);
                fillRect.offsetMin = Vector2.zero;
                fillRect.offsetMax = Vector2.zero;
                bar.root.localScale = Vector3.one * (1f + (bounce * 0.07f));

                if (bar.flash != null)
                {
                    Color color = flashColor;
                    color.a *= 1f - p;
                    bar.flash.color = color;
                }

                yield return null;
            }

            fillRect.anchorMax = new Vector2(targetFill, 1f);
            fillRect.offsetMin = Vector2.zero;
            fillRect.offsetMax = Vector2.zero;
            bar.root.localScale = Vector3.one;
            if (bar.flash != null)
            {
                Color color = bar.flash.color;
                color.a = 0f;
                bar.flash.color = color;
            }

            _currencyBarGainRoutine = null;
        }

        private void SetSelectedInfoButtonVisible(bool visible)
        {
            if (_hud == null || _hud.selectedInfoButton == null)
            {
                return;
            }

            _hud.selectedInfoButton.gameObject.SetActive(visible);
        }

        private void SetHudGrowthBonus(int bonus, bool visible)
        {
            if (_hud == null || _hud.growthBonusRoot == null || _hud.growthBonusText == null)
            {
                return;
            }

            _hud.growthBonusRoot.gameObject.SetActive(visible);
            if (!visible)
            {
                return;
            }

            _hud.growthBonusText.text = $"+{Mathf.Max(0, bonus)}";
        }

        private void RefreshBottomUi()
        {
            if (_hud == null)
            {
                return;
            }

            bool modalBottomScreenOpen = IsBottomScreenOpen();
            bool buildRibbonOpen = IsBuildRibbonOpen();

            if (_hud.bottomMenuRoot != null)
            {
                _hud.bottomMenuRoot.gameObject.SetActive(!modalBottomScreenOpen && !buildRibbonOpen);
            }

            if (_hud.bottomScreenRoot != null)
            {
                _hud.bottomScreenRoot.gameObject.SetActive(modalBottomScreenOpen);
            }

            if (_hud.buildRibbonRoot != null)
            {
                _hud.buildRibbonRoot.gameObject.SetActive(buildRibbonOpen);
            }

            if (_hud.bottomTabs != null)
            {
                for (int i = 0; i < _hud.bottomTabs.Length; i++)
                {
                    BottomMenuTabRefs tabRefs = _hud.bottomTabs[i];
                    if (tabRefs == null || tabRefs.background == null || tabRefs.label == null)
                    {
                        continue;
                    }

                    bool isActive = _openBottomTab == tabRefs.tab && !modalBottomScreenOpen && !buildRibbonOpen;
                    if (tabRefs.background != null)
                    {
                        tabRefs.background.color = tabRefs.hasBackground
                            ? (isActive ? BottomMenuTabActiveColor : BottomMenuTabNormalColor)
                            : new Color(1f, 1f, 1f, 0f);
                    }

                    if (tabRefs.frameGlow != null)
                    {
                        tabRefs.frameGlow.color = isActive
                            ? new Color(0.98f, 0.8f, 0.34f, 0.3f)
                            : new Color(0.96f, 0.78f, 0.28f, 0.16f);
                    }

                    if (tabRefs.iconImage != null)
                    {
                        tabRefs.iconImage.color = isActive
                            ? Color.white
                            : new Color(1f, 1f, 1f, 0.96f);
                    }

                    tabRefs.label.color = isActive ? Color.white : BottomMenuTabLabelColor;
                    bool showQuestNotifier = tabRefs.tab == BottomMenuTab.Quest && HasClaimableQuestRewards();
                    if (tabRefs.notifierRoot != null)
                    {
                        tabRefs.notifierRoot.gameObject.SetActive(showQuestNotifier);
                        if (!showQuestNotifier)
                        {
                            tabRefs.notifierRoot.localRotation = Quaternion.identity;
                        }
                    }

                    RefreshMailTabRewardPreview(tabRefs);
                }
            }

            SetScreenVisible(_hud.shopScreen, _openBottomTab == BottomMenuTab.Shop);
            SetScreenVisible(_hud.mailScreen, _openBottomTab == BottomMenuTab.Mail);
            SetScreenVisible(_hud.questScreen, _openBottomTab == BottomMenuTab.Quest);

            RefreshBuildScreen();
            RefreshMailScreen();
            RefreshQuestScreen();
            RefreshBoardViewMode(true);
        }

        private void RefreshMailTabRewardPreview(BottomMenuTabRefs tabRefs)
        {
            if (tabRefs == null || tabRefs.rewardPreviewRoot == null || tabRefs.rewardPreviewIcon == null)
            {
                return;
            }

            Sprite sprite = null;
            Color tint = Color.white;
            bool showPreview = tabRefs.tab == BottomMenuTab.Mail
                && _mailQueue.Count > 0
                && TryGetRewardPreview(_mailQueue[0].itemId, out sprite, out tint, out _);
            tabRefs.rewardPreviewRoot.gameObject.SetActive(showPreview);
            if (!showPreview)
            {
                return;
            }

            tabRefs.rewardPreviewIcon.sprite = sprite != null ? sprite : _solidSprite;
            tabRefs.rewardPreviewIcon.color = tint;
        }

        private void AnimateMailRewardPreviewGlow()
        {
            if (_hud == null || _hud.bottomTabs == null)
            {
                return;
            }

            for (int i = 0; i < _hud.bottomTabs.Length; i++)
            {
                BottomMenuTabRefs tab = _hud.bottomTabs[i];
                if (tab == null || tab.tab != BottomMenuTab.Mail || tab.rewardPreviewGlow == null)
                {
                    continue;
                }

                bool active = tab.rewardPreviewRoot != null && tab.rewardPreviewRoot.gameObject.activeSelf;
                tab.rewardPreviewGlow.gameObject.SetActive(active);
                if (!active)
                {
                    continue;
                }

                float time = Time.unscaledTime;
                tab.rewardPreviewGlow.localRotation = Quaternion.Euler(0f, 0f, time * -64f);
                float pulse = 1f + (Mathf.Sin(time * 5.2f) * 0.075f);
                tab.rewardPreviewGlow.localScale = Vector3.one * pulse;
            }
        }

        private static void SetScreenVisible(ScreenRefs screen, bool visible)
        {
            if (screen == null || screen.root == null)
            {
                return;
            }

            screen.root.gameObject.SetActive(visible);
        }

        private void HandleBottomTabPressed(BottomMenuTab tab, RectTransform sourceRect)
        {
            switch (tab)
            {
                case BottomMenuTab.Shop:
                case BottomMenuTab.Build:
                case BottomMenuTab.Mail:
                case BottomMenuTab.Quest:
                    _openBottomTab = tab;
                    RefreshBottomUi();
                    break;
                case BottomMenuTab.Tech:
                    ShowUiFeedback(GetRectScreenCenter(sourceRect), "Технологии добавятся в будущих апдейтах", new Color(0.86f, 0.8f, 1f, 1f));
                    break;
            }
        }

        private void CloseBottomScreen()
        {
            HideQuestInfoPopup();
            _openBottomTab = BottomMenuTab.None;
            RefreshBottomUi();
        }

        private void RefreshBuildScreen()
        {
            if (_hud == null)
            {
                return;
            }

            if (_hud.buildStraw != null)
            {
                _hud.buildStraw.text = FormatCompactCount(_straw);
            }

            if (_hud.buildWood != null)
            {
                _hud.buildWood.text = FormatCompactCount(_wood);
            }

            if (_hud.buildStone != null)
            {
                _hud.buildStone.text = FormatCompactCount(_stone);
            }

            if (_hud.buildSteel != null)
            {
                _hud.buildSteel.text = FormatCompactCount(_steel);
            }

            if (_hud.buildGlass != null)
            {
                _hud.buildGlass.text = FormatCompactCount(_glass);
            }

            if (_hud.buildOfferRefs == null)
            {
                return;
            }

            for (int i = 0; i < _hud.buildOfferRefs.Length; i++)
            {
                BuildOfferRefs refs = _hud.buildOfferRefs[i];
                if (refs == null || refs.priceValueText == null)
                {
                    continue;
                }

                bool isUnlocked = IsBuildOfferUnlocked(refs.offer.itemId);
                if (refs.card != null)
                {
                    refs.card.gameObject.SetActive(isUnlocked);
                }

                if (!isUnlocked)
                {
                    continue;
                }

                bool canAfford = GetResourceAmount(refs.offer.costResource) >= refs.offer.costAmount;
                refs.priceValueText.text = refs.offer.costAmount.ToString(CultureInfo.InvariantCulture);
                refs.priceValueText.color = canAfford
                    ? new Color(1f, 0.94f, 0.66f, 1f)
                    : new Color(1f, 0.66f, 0.6f, 1f);

                if (refs.priceIcon != null)
                {
                    if (TryLoadUiSprite(GetResourceUiSpriteResource(refs.offer.costResource), out Sprite priceSprite))
                    {
                        refs.priceIcon.sprite = priceSprite;
                    }

                    refs.priceIcon.color = canAfford
                        ? Color.white
                        : new Color(1f, 0.76f, 0.72f, 0.95f);
                }

                if (refs.background != null)
                {
                    refs.background.color = canAfford
                        ? BottomScreenCardColor
                        : new Color(0.46f, 0.18f, 0.3f, 0.97f);
                }
            }

            if (_hud.buildEmptyText != null)
            {
                bool hasAnyUnlockedOffer = false;
                for (int i = 0; i < _hud.buildOfferRefs.Length; i++)
                {
                    if (_hud.buildOfferRefs[i] != null && IsBuildOfferUnlocked(_hud.buildOfferRefs[i].offer.itemId))
                    {
                        hasAnyUnlockedOffer = true;
                        break;
                    }
                }

                _hud.buildEmptyText.gameObject.SetActive(!hasAnyUnlockedOffer);
            }
        }

        private void RefreshMailScreen()
        {
            if (_hud == null)
            {
                return;
            }

            if (_hud.mailQueueText != null)
            {
                _hud.mailQueueText.text = $"FIFO Queue: {_mailQueue.Count}  |  oldest first";
            }

            bool hasMail = _mailQueue.Count > 0;
            if (_hud.mailEntryButton != null)
            {
                _hud.mailEntryButton.gameObject.SetActive(hasMail);
            }

            RefreshMailQueueStrip(hasMail);

            if (_hud.mailEmptyText != null)
            {
                _hud.mailEmptyText.gameObject.SetActive(!hasMail);
            }

            if (!hasMail)
            {
                return;
            }

            MailEntry entry = _mailQueue[0];
            if (_definitions.TryGetValue(entry.itemId, out ItemDefinition definition))
            {
                Text[] mailTexts = _hud.mailEntryButton.GetComponentsInChildren<Text>(true);
                for (int i = 0; i < mailTexts.Length; i++)
                {
                    if (mailTexts[i].name == "Title")
                    {
                        mailTexts[i].text = definition.name;
                    }
                    else if (mailTexts[i].name == "Description")
                    {
                        mailTexts[i].text = "Tap to claim the oldest queued reward.";
                    }
                }

                if (_hud.mailEntryMeta != null)
                {
                    _hud.mailEntryMeta.text = $"FIFO reward  |  {Mathf.Max(1, _mailQueue.Count)} waiting";
                }

                if (_hud.mailEntryIcon != null)
                {
                    if (TryLoadItemSprite(definition, out Sprite sprite))
                    {
                        _hud.mailEntryIcon.sprite = sprite;
                        _hud.mailEntryIcon.color = Color.white;
                    }
                    else
                    {
                        _hud.mailEntryIcon.sprite = _solidSprite;
                        _hud.mailEntryIcon.color = definition.color;
                    }
                }
            }
        }

        private void RefreshMailQueueStrip(bool hasMail)
        {
            if (_hud == null || _hud.mailQueueStripPanel == null || _hud.mailQueueStripContent == null)
            {
                return;
            }

            _hud.mailQueueStripPanel.gameObject.SetActive(hasMail);
            ClearUiChildren(_hud.mailQueueStripContent);
            if (!hasMail)
            {
                return;
            }

            for (int i = 0; i < _mailQueue.Count; i++)
            {
                CreateMailQueueChip(_hud.mailQueueStripContent, _mailQueue[i], i);
            }

            Canvas.ForceUpdateCanvases();
            LayoutRebuilder.ForceRebuildLayoutImmediate(_hud.mailQueueStripContent);
        }

        private void CreateMailQueueChip(Transform parent, MailEntry entry, int index)
        {
            Image chip = CreatePanel(
                parent,
                $"MailQueue_{index}",
                index == 0 ? new Color(0.28f, 0.56f, 0.32f, 0.98f) : new Color(0.42f, 0.24f, 0.16f, 0.96f),
                Vector2.zero,
                Vector2.one);
            RectTransform rect = chip.rectTransform;
            rect.sizeDelta = new Vector2(96f, 96f);
            LayoutElement layout = chip.gameObject.AddComponent<LayoutElement>();
            layout.minWidth = 96f;
            layout.preferredWidth = 96f;
            layout.minHeight = 96f;
            layout.preferredHeight = 96f;

            PopulateRewardIcon(chip.transform, entry != null ? entry.itemId : string.Empty, "?");
            Text orderText = CreateOutlinedUiText(
                chip.transform,
                "Order",
                18,
                FontStyle.Bold,
                TextAnchor.MiddleCenter,
                new Vector2(0.02f, 0.68f),
                new Vector2(0.3f, 0.96f),
                new Color(1f, 0.96f, 0.88f, 1f),
                new Color(0.12f, 0.06f, 0.03f, 0.96f),
                new Vector2(1.5f, -1.5f));
            orderText.text = (index + 1).ToString(CultureInfo.InvariantCulture);

            if (index == 0)
            {
                CreateOutlinedUiText(
                    chip.transform,
                    "CurrentLabel",
                    15,
                    FontStyle.Bold,
                    TextAnchor.MiddleCenter,
                    new Vector2(0.34f, 0.72f),
                    new Vector2(0.96f, 0.95f),
                    new Color(0.96f, 1f, 0.9f, 1f),
                    new Color(0.08f, 0.12f, 0.06f, 0.95f),
                    new Vector2(1.2f, -1.2f)).text = "Next";
            }
        }

        private bool HasClaimableQuestRewards()
        {
            QuestTierDefinition currentTier = GetCurrentQuestTier(out bool allQuestTiersCompleted);
            if (currentTier == null || allQuestTiersCompleted)
            {
                return false;
            }

            return HasClaimableQuestRewardInTier(currentTier);
        }

        private bool HasClaimableQuestRewardInTier(QuestTierDefinition tier)
        {
            if (tier == null || tier.tasks == null)
            {
                return false;
            }

            for (int taskIndex = 0; taskIndex < tier.tasks.Length; taskIndex++)
            {
                QuestTaskDefinition task = tier.tasks[taskIndex];
                if (task != null && IsQuestTaskComplete(task) && !IsQuestTaskClaimed(task, tier.tier))
                {
                    return true;
                }
            }

            return false;
        }

        private void RefreshQuestScreen()
        {
            if (_hud == null || _hud.questScreen == null || _hud.questScrollContent == null)
            {
                return;
            }

            if (_hud.questScreen.root != null && !_hud.questScreen.root.gameObject.activeSelf)
            {
                return;
            }

            ClearUiChildren(_hud.questScrollContent);

            bool allQuestTiersCompleted;
            QuestTierDefinition currentTier = GetCurrentQuestTier(out allQuestTiersCompleted);
            if (currentTier == null)
            {
                return;
            }

            if (_hud.questScreen.title != null)
            {
                _hud.questScreen.title.text = allQuestTiersCompleted ? "Quest Progress" : currentTier.title;
            }

            CreateQuestRewardCard(_hud.questScrollContent, currentTier, allQuestTiersCompleted);
            for (int i = 0; i < currentTier.tasks.Length; i++)
            {
                CreateQuestTaskCard(_hud.questScrollContent, currentTier, currentTier.tasks[i]);
            }

            if (allQuestTiersCompleted)
            {
                Image donePanel = CreatePanel(_hud.questScrollContent, "DonePanel", new Color(0.26f, 0.46f, 0.28f, 0.96f), Vector2.zero, Vector2.one);
                ConfigureVerticalLayoutChild(donePanel.rectTransform, 138f);
                CreateOutlinedUiText(donePanel.transform, "DoneTitle", 30, FontStyle.Bold, TextAnchor.MiddleCenter, new Vector2(0.08f, 0.48f), new Vector2(0.92f, 0.84f), new Color(1f, 0.95f, 0.78f, 1f), new Color(0.12f, 0.06f, 0.03f, 0.96f), new Vector2(2f, -2f)).text = "All six quest tiers are complete";
                CreateOutlinedUiText(donePanel.transform, "DoneBody", 25, FontStyle.Bold, TextAnchor.MiddleCenter, new Vector2(0.08f, 0.12f), new Vector2(0.92f, 0.46f), new Color(0.92f, 0.96f, 0.9f, 0.94f), new Color(0.12f, 0.06f, 0.03f, 0.9f), new Vector2(2f, -2f)).text = "Wait for future updates";
            }

            Canvas.ForceUpdateCanvases();
            LayoutRebuilder.ForceRebuildLayoutImmediate(_hud.questScrollContent);
            if (_hud.questScroll != null)
            {
                _hud.questScroll.verticalNormalizedPosition = 1f;
            }
        }

        private void CreateQuestRewardCard(Transform parent, QuestTierDefinition tierDefinition, bool allQuestTiersCompleted)
        {
            if (tierDefinition == null)
            {
                return;
            }

            Image card = CreatePanel(parent, $"QuestReward_{tierDefinition.tier}", QuestRewardCardColor, Vector2.zero, Vector2.one);
            ConfigureVerticalLayoutChild(card.rectTransform, 260f);

            Image iconFrame = CreatePanel(card.transform, "IconFrame", new Color(0.7f, 0.49f, 0.25f, 0.96f), new Vector2(0.04f, 0.14f), new Vector2(0.34f, 0.88f));
            PopulateRewardIcon(iconFrame.transform, tierDefinition.unlockRewardItemId, "UNL");

            int completedTaskCount = GetQuestCompletedTaskCount(tierDefinition);
            int taskCount = Mathf.Max(1, tierDefinition.tasks != null ? tierDefinition.tasks.Length : 4);
            int claimedTaskRewardCount = GetQuestClaimedTaskRewardCount(tierDefinition);
            CreateOutlinedUiText(card.transform, "UnlockTitle", 34, FontStyle.Bold, TextAnchor.MiddleLeft, new Vector2(0.38f, 0.64f), new Vector2(0.9f, 0.88f), new Color(1f, 0.95f, 0.78f, 1f), new Color(0.12f, 0.06f, 0.03f, 0.96f), new Vector2(2f, -2f)).text = $"Unlock: {GetQuestUnlockTitle(tierDefinition)}";
            CreateOutlinedUiText(card.transform, "Progress", 26, FontStyle.Bold, TextAnchor.MiddleLeft, new Vector2(0.38f, 0.44f), new Vector2(0.9f, 0.62f), new Color(0.95f, 0.98f, 0.92f, 0.96f), new Color(0.12f, 0.06f, 0.03f, 0.92f), new Vector2(2f, -2f)).text = $"{Mathf.Min(completedTaskCount, taskCount)}/{taskCount} Tasks Completed";

            string rewardBodyText = allQuestTiersCompleted
                ? "Everything in the current quest list is complete."
                : GetQuestRewardDescription(tierDefinition);
            CreateOutlinedUiText(card.transform, "Body", 24, FontStyle.Normal, TextAnchor.UpperLeft, new Vector2(0.38f, 0.16f), new Vector2(0.94f, 0.42f), new Color(0.95f, 0.93f, 0.86f, 0.96f), new Color(0.12f, 0.06f, 0.03f, 0.9f), new Vector2(1.5f, -1.5f)).text = rewardBodyText;

            bool canShowInfo = !string.IsNullOrWhiteSpace(rewardBodyText);
            if (canShowInfo)
            {
                Button infoButton = CreateMiniIconButton(card.transform, "InfoButton", "i", new Vector2(0.9f, 0.72f), new Vector2(0.97f, 0.9f));
                infoButton.onClick.AddListener(() => ShowQuestInfoPopup(GetQuestUnlockTitle(tierDefinition), rewardBodyText));
            }

            if (IsQuestTierRewardClaimed(tierDefinition.tier))
            {
                Image donePanel = CreatePanel(card.transform, "DonePanel", new Color(0.18f, 0.54f, 0.3f, 0.98f), new Vector2(0.38f, 0.06f), new Vector2(0.94f, 0.18f));
                CreateOutlinedUiText(donePanel.transform, "DoneText", 28, FontStyle.Bold, TextAnchor.MiddleCenter, new Vector2(0f, 0f), new Vector2(1f, 1f), QuestDoneColor, new Color(0.06f, 0.12f, 0.08f, 0.95f), new Vector2(2f, -2f)).text = "Unlocked";
            }
            else
            {
                Image progressTrack = CreatePanel(card.transform, "TierProgressTrack", QuestProgressTrackColor, new Vector2(0.38f, 0.06f), new Vector2(0.94f, 0.18f));
                bool allTasksComplete = IsQuestTierCompleted(tierDefinition);
                float fill = allTasksComplete
                    ? Mathf.Clamp01(claimedTaskRewardCount / (float)taskCount)
                    : Mathf.Clamp01(completedTaskCount / (float)taskCount);
                CreatePanel(progressTrack.transform, "ProgressFill", QuestProgressFillColor, new Vector2(0f, 0f), new Vector2(fill, 1f), false);
                string progressLabel = allTasksComplete
                    ? $"{Mathf.Min(claimedTaskRewardCount, taskCount)}/{taskCount} Rewards Claimed"
                    : $"{Mathf.Min(completedTaskCount, taskCount)}/{taskCount} Tasks";
                CreateOutlinedUiText(progressTrack.transform, "ProgressText", 24, FontStyle.Bold, TextAnchor.MiddleCenter, new Vector2(0f, 0f), new Vector2(1f, 1f), new Color(0.98f, 1f, 1f, 1f), new Color(0.07f, 0.09f, 0.15f, 0.96f), new Vector2(1.5f, -1.5f)).text = progressLabel;
            }
        }

        private void CreateQuestTaskCard(Transform parent, QuestTierDefinition tierDefinition, QuestTaskDefinition task)
        {
            if (tierDefinition == null || task == null)
            {
                return;
            }

            Image card = CreatePanel(parent, $"QuestTask_{tierDefinition.tier}_{task.index}", QuestTaskCardColor, Vector2.zero, Vector2.one);
            ConfigureVerticalLayoutChild(card.rectTransform, 170f);
            CreatePanel(card.transform, "Inset", QuestTaskCardDarkColor, new Vector2(0.01f, 0.02f), new Vector2(0.99f, 0.98f));

            CreateOutlinedUiText(card.transform, "Title", 25, FontStyle.Bold, TextAnchor.UpperLeft, new Vector2(0.04f, 0.56f), new Vector2(0.66f, 0.9f), new Color(1f, 0.96f, 0.88f, 1f), new Color(0.14f, 0.07f, 0.03f, 0.96f), new Vector2(2f, -2f)).text = task.title;

            int progress = GetQuestTaskProgress(task);
            int target = Mathf.Max(1, task.targetCount);
            Image progressTrack = CreatePanel(card.transform, "ProgressTrack", QuestProgressTrackColor, new Vector2(0.04f, 0.16f), new Vector2(0.66f, 0.34f));
            float fill = Mathf.Clamp01(progress / (float)target);
            CreatePanel(progressTrack.transform, "ProgressFill", QuestProgressFillColor, new Vector2(0f, 0f), new Vector2(fill, 1f), false);
            string progressText = IsQuestTaskComplete(task) ? "Done" : $"{Mathf.Min(progress, target)}/{target}";
            CreateOutlinedUiText(progressTrack.transform, "ProgressText", 20, FontStyle.Bold, TextAnchor.MiddleCenter, new Vector2(0f, 0f), new Vector2(1f, 1f), new Color(0.98f, 1f, 1f, 1f), new Color(0.07f, 0.09f, 0.15f, 0.96f), new Vector2(1.5f, -1.5f)).text = progressText;

            string note = GetQuestTaskInfoText(task);
            if (!string.IsNullOrWhiteSpace(note))
            {
                Button infoButton = CreateMiniIconButton(card.transform, "InfoButton", "i", new Vector2(0.6f, 0.62f), new Vector2(0.66f, 0.88f));
                infoButton.onClick.AddListener(() => ShowQuestInfoPopup(task.title, note));
            }

            bool claimed = IsQuestTaskClaimed(task, tierDefinition.tier);
            bool isComplete = IsQuestTaskComplete(task);
            if (claimed)
            {
                Image donePanel = CreatePanel(card.transform, "DoneState", new Color(0.2f, 0.56f, 0.32f, 0.98f), new Vector2(0.72f, 0.14f), new Vector2(0.96f, 0.86f));
                CreateOutlinedUiText(donePanel.transform, "DoneCheck", 52, FontStyle.Bold, TextAnchor.MiddleCenter, new Vector2(0.16f, 0.34f), new Vector2(0.84f, 0.86f), QuestDoneColor, new Color(0.08f, 0.12f, 0.08f, 0.94f), new Vector2(2f, -2f)).text = "✓";
                CreateOutlinedUiText(donePanel.transform, "DoneLabel", 20, FontStyle.Bold, TextAnchor.MiddleCenter, new Vector2(0.08f, 0.08f), new Vector2(0.92f, 0.34f), QuestDoneColor, new Color(0.08f, 0.12f, 0.08f, 0.9f), new Vector2(1.5f, -1.5f)).text = "Claimed";
                return;
            }

            Image rewardPanel = CreatePanel(card.transform, "RewardPanel", isComplete ? QuestClaimColor : new Color(0.34f, 0.44f, 0.26f, 0.96f), new Vector2(0.72f, 0.14f), new Vector2(0.96f, 0.86f));
            PopulateRewardIcon(rewardPanel.transform, task.rewardItemId, "R");
            CreateOutlinedUiText(rewardPanel.transform, "RewardLabel", 18, FontStyle.Bold, TextAnchor.MiddleCenter, new Vector2(0.08f, 0.04f), new Vector2(0.92f, 0.18f), new Color(0.98f, 0.97f, 0.92f, 1f), new Color(0.1f, 0.07f, 0.03f, 0.9f), new Vector2(1.5f, -1.5f)).text = "Reward";
            if (isComplete)
            {
                Image notifierBadge = CreatePanel(rewardPanel.transform, "NotifierBadge", new Color(0.9f, 0.18f, 0.16f, 0.98f), new Vector2(0.7f, 0.72f), new Vector2(0.96f, 0.96f));
                CreateOutlinedUiText(notifierBadge.transform, "NotifierText", 20, FontStyle.Bold, TextAnchor.MiddleCenter, new Vector2(0f, 0f), new Vector2(1f, 1f), new Color(1f, 0.98f, 0.94f, 1f), new Color(0.34f, 0.04f, 0.02f, 0.96f), new Vector2(1.5f, -1.5f)).text = "!";
                Button claimButton = rewardPanel.gameObject.AddComponent<Button>();
                claimButton.transition = Selectable.Transition.None;
                claimButton.onClick.AddListener(() => ClaimQuestTaskReward(tierDefinition, task));
            }
        }

        private void PopulateRewardIcon(Transform parent, string itemId, string fallbackLabel)
        {
            Image iconFrame = CreatePanel(parent, "RewardIconFrame", new Color(0.95f, 0.88f, 0.7f, 0.18f), new Vector2(0.12f, 0.22f), new Vector2(0.88f, 0.84f));
            FitRectSquareInParent(iconFrame.rectTransform);
            Image iconImage = CreateSpriteImage(iconFrame.transform, "Icon", _solidSprite, new Vector2(0.08f, 0.08f), new Vector2(0.92f, 0.92f));
            if (TryGetRewardPreview(itemId, out Sprite sprite, out Color tint, out string shortLabel))
            {
                iconImage.sprite = sprite != null ? sprite : _solidSprite;
                iconImage.color = tint;
                if (sprite == null)
                {
                    CreateOutlinedUiText(iconFrame.transform, "FallbackLabel", 22, FontStyle.Bold, TextAnchor.MiddleCenter, new Vector2(0.08f, 0.08f), new Vector2(0.92f, 0.92f), new Color(0.1f, 0.12f, 0.16f, 1f), new Color(1f, 1f, 1f, 0f), Vector2.zero).text = string.IsNullOrWhiteSpace(shortLabel) ? fallbackLabel : shortLabel;
                }
            }
            else
            {
                iconImage.color = new Color(0.88f, 0.76f, 0.42f, 1f);
                CreateOutlinedUiText(iconFrame.transform, "FallbackLabel", 22, FontStyle.Bold, TextAnchor.MiddleCenter, new Vector2(0.08f, 0.08f), new Vector2(0.92f, 0.92f), new Color(0.1f, 0.12f, 0.16f, 1f), new Color(1f, 1f, 1f, 0f), Vector2.zero).text = fallbackLabel;
            }
        }

        private static void FitRectSquareInParent(RectTransform rect)
        {
            if (rect == null)
            {
                return;
            }

            AspectRatioFitter fitter = rect.gameObject.AddComponent<AspectRatioFitter>();
            fitter.aspectMode = AspectRatioFitter.AspectMode.FitInParent;
            fitter.aspectRatio = 1f;
        }

        private bool TryGetRewardPreview(string itemId, out Sprite sprite, out Color tint, out string shortLabel)
        {
            sprite = null;
            tint = new Color(0.88f, 0.76f, 0.42f, 1f);
            shortLabel = string.Empty;
            if (string.IsNullOrWhiteSpace(itemId))
            {
                return false;
            }

            if (!_definitions.TryGetValue(itemId, out ItemDefinition definition))
            {
                return false;
            }

            shortLabel = definition.shortLabel;
            if (string.Equals(definition.id, "dragon_unlock", StringComparison.Ordinal) && TryLoadDragonSprite(out sprite))
            {
                tint = Color.white;
                return true;
            }

            if (TryLoadItemSprite(definition, out sprite))
            {
                tint = Color.white;
                return true;
            }

            tint = definition.color;
            return true;
        }

        private string GetQuestRewardDescription(QuestTierDefinition tierDefinition)
        {
            if (tierDefinition == null || string.IsNullOrWhiteSpace(tierDefinition.unlockRewardItemId))
            {
                return "Quest unlock reward";
            }

            if (_definitions.TryGetValue(tierDefinition.unlockRewardItemId, out ItemDefinition definition))
            {
                if (definition.type == ItemType.Generator || string.Equals(definition.id, "barn_1", StringComparison.Ordinal) || string.Equals(definition.id, "roost_1", StringComparison.Ordinal) || string.Equals(definition.id, "silo_1", StringComparison.Ordinal))
                {
                    return $"Unlocks {definition.name} in Build.";
                }

                return definition.description;
            }

            return "Quest unlock reward";
        }

        private string GetQuestTaskInfoText(QuestTaskDefinition task)
        {
            if (task == null)
            {
                return string.Empty;
            }

            if (!string.IsNullOrWhiteSpace(task.note))
            {
                return task.note;
            }

            if (_definitions.TryGetValue(task.rewardItemId, out ItemDefinition rewardDefinition))
            {
                return rewardDefinition.description;
            }

            return string.Empty;
        }

        private void ShowQuestInfoPopup(string title, string body)
        {
            if (_hud == null || _hud.questInfoOverlay == null || _hud.questInfoTitle == null || _hud.questInfoBody == null)
            {
                return;
            }

            _hud.questInfoTitle.text = string.IsNullOrWhiteSpace(title) ? "Info" : title;
            _hud.questInfoBody.text = string.IsNullOrWhiteSpace(body) ? "More details will be added later." : body;
            _hud.questInfoOverlay.gameObject.SetActive(true);
        }

        private void HideQuestInfoPopup()
        {
            if (_hud == null || _hud.questInfoOverlay == null)
            {
                return;
            }

            _hud.questInfoOverlay.gameObject.SetActive(false);
        }

        private bool CanShowItemDetail(ItemDefinition definition)
        {
            return definition != null
                && (IsCashOutResource(definition)
                    || IsEnergyRestoreConsumable(definition)
                    || !string.IsNullOrWhiteSpace(definition.evolutionLineId));
        }

        private void ShowSelectedItemDetailTooltip()
        {
            if (_selected == null)
            {
                return;
            }

            ShowItemDetailTooltip(_selected.definition);
        }

        private void ShowItemDetailTooltip(ItemDefinition definition)
        {
            if (!CanShowItemDetail(definition)
                || _hud == null
                || _hud.itemDetailOverlay == null
                || _hud.itemDetailTitle == null
                || _hud.itemDetailBody == null
                || _hud.itemDetailEvolutionRoot == null)
            {
                return;
            }

            _detailLeftPointer = null;
            _detailRightPointer = null;
            ClearUiChildren(_hud.itemDetailEvolutionRoot);

            _hud.itemDetailTitle.text = IsEnergyRestoreConsumable(definition)
                ? definition.name
                : (definition.level > 0 ? $"{definition.name} Lv {definition.level}" : definition.name);
            _hud.itemDetailBody.text = GetItemDetailDescription(definition);

            List<ItemDefinition> evolutionLine = GetEvolutionLine(definition);
            for (int i = 0; i < evolutionLine.Count; i++)
            {
                CreateEvolutionRow(_hud.itemDetailEvolutionRoot, evolutionLine[i], string.Equals(evolutionLine[i].id, definition.id, StringComparison.Ordinal));
            }

            _hud.itemDetailOverlay.gameObject.SetActive(true);
            Canvas.ForceUpdateCanvases();
            LayoutRebuilder.ForceRebuildLayoutImmediate(_hud.itemDetailEvolutionRoot);
        }

        private void HideItemDetailTooltip()
        {
            _detailLeftPointer = null;
            _detailRightPointer = null;
            if (_hud == null || _hud.itemDetailOverlay == null)
            {
                return;
            }

            _hud.itemDetailOverlay.gameObject.SetActive(false);
        }

        private void ShowEnergyRestoreOverflowConfirm(ItemInstance item)
        {
            if (!IsActiveItemInstance(item)
                || _hud == null
                || _hud.energyRestoreOverflowOverlay == null)
            {
                return;
            }

            _pendingEnergyRestoreItem = item;
            _pendingEnergyRestoreCell = item.cell;
            if (_hud.energyRestoreOverflowTitle != null)
            {
                _hud.energyRestoreOverflowTitle.text = "Are you sure?";
            }

            if (_hud.energyRestoreOverflowBody != null)
            {
                _hud.energyRestoreOverflowBody.text = "Feeding this barrel would waste some resources. Spend resources first or continue anyway.";
            }

            _hud.energyRestoreOverflowOverlay.gameObject.SetActive(true);
            _hud.energyRestoreOverflowOverlay.SetAsLastSibling();
        }

        private void HideEnergyRestoreOverflowConfirm()
        {
            if (IsActiveItemInstance(_pendingEnergyRestoreItem) && IsCellValid(_pendingEnergyRestoreCell))
            {
                StartCoroutine(AnimateMoveToCell(_pendingEnergyRestoreItem, _pendingEnergyRestoreCell, 0.12f));
            }

            ClearEnergyRestoreOverflowConfirm();
        }

        private void ConfirmEnergyRestoreOverflowFeed()
        {
            ItemInstance item = _pendingEnergyRestoreItem;
            ClearEnergyRestoreOverflowConfirm();
            if (IsActiveItemInstance(item))
            {
                ConsumeEnergyRestoreBarrel(item);
            }
        }

        private void ClearEnergyRestoreOverflowConfirm()
        {
            if (_hud != null && _hud.energyRestoreOverflowOverlay != null)
            {
                _hud.energyRestoreOverflowOverlay.gameObject.SetActive(false);
            }

            _pendingEnergyRestoreItem = null;
            _pendingEnergyRestoreCell = new Vector2Int(-1, -1);
        }

        private string GetItemDetailDescription(ItemDefinition definition)
        {
            if (definition == null)
            {
                return string.Empty;
            }

            if (IsCashOutResource(definition))
            {
                return $"Used for new buildings and tools. Feed it to the dragon to cash out {GetResourceDisplayName(definition.cashOutResource)}.";
            }

            if (IsEnergyRestoreConsumable(definition))
            {
                return "Gain resources instantly. Higher resource caps grant more resources.";
            }

            return definition.description;
        }

        private List<ItemDefinition> GetEvolutionLine(ItemDefinition definition)
        {
            List<ItemDefinition> line = new List<ItemDefinition>();
            if (definition == null)
            {
                return line;
            }

            string lineId = definition.evolutionLineId;
            if (string.IsNullOrWhiteSpace(lineId))
            {
                line.Add(definition);
                return line;
            }

            foreach (KeyValuePair<string, ItemDefinition> pair in _definitions)
            {
                ItemDefinition candidate = pair.Value;
                if (candidate != null && string.Equals(candidate.evolutionLineId, lineId, StringComparison.Ordinal))
                {
                    line.Add(candidate);
                }
            }

            line.Sort((a, b) => a.level.CompareTo(b.level));
            return line;
        }

        private void CreateEvolutionRow(Transform parent, ItemDefinition definition, bool isCurrent)
        {
            if (definition == null)
            {
                return;
            }

            Image row = CreatePanel(
                parent,
                $"EvolutionRow_{definition.id}",
                isCurrent ? new Color(0.42f, 0.22f, 0.12f, 0.98f) : new Color(0.31f, 0.18f, 0.11f, 0.96f),
                Vector2.zero,
                Vector2.one);
            ConfigureVerticalLayoutChild(row.rectTransform, 112f);

            Image iconFrame = CreatePanel(row.transform, "IconFrame", new Color(0.95f, 0.88f, 0.7f, 0.16f), new Vector2(0.04f, 0.14f), new Vector2(0.34f, 0.86f));
            Image icon = CreateSpriteImage(iconFrame.transform, "Icon", _solidSprite, new Vector2(0.08f, 0.08f), new Vector2(0.92f, 0.92f));
            if (TryLoadItemSprite(definition, out Sprite itemSprite))
            {
                icon.sprite = itemSprite;
                icon.color = Color.white;
            }
            else
            {
                icon.color = definition.color;
            }

            CreateOutlinedUiText(row.transform, "Level", 26, FontStyle.Bold, TextAnchor.MiddleLeft, new Vector2(0.38f, 0.18f), new Vector2(0.64f, 0.82f), new Color(1f, 0.96f, 0.84f, 1f), new Color(0.12f, 0.06f, 0.03f, 0.96f), new Vector2(2f, -2f)).text = $"Lvl {definition.level}";
            CreateFeedRewardBadge(row.transform, definition, new Vector2(0.66f, 0.12f), new Vector2(0.96f, 0.88f));

            if (!isCurrent)
            {
                return;
            }

            Text leftPointer = CreateOutlinedUiText(row.transform, "LeftPointer", 42, FontStyle.Bold, TextAnchor.MiddleCenter, new Vector2(-0.13f, 0.24f), new Vector2(0f, 0.76f), new Color(0.92f, 0.95f, 1f, 1f), new Color(0.02f, 0.02f, 0.04f, 0.95f), new Vector2(2f, -2f));
            leftPointer.text = ">";
            Text rightPointer = CreateOutlinedUiText(row.transform, "RightPointer", 42, FontStyle.Bold, TextAnchor.MiddleCenter, new Vector2(1f, 0.24f), new Vector2(1.13f, 0.76f), new Color(0.92f, 0.95f, 1f, 1f), new Color(0.02f, 0.02f, 0.04f, 0.95f), new Vector2(2f, -2f));
            rightPointer.text = "<";
            _detailLeftPointer = leftPointer.rectTransform;
            _detailRightPointer = rightPointer.rectTransform;
            _detailLeftPointerBasePosition = _detailLeftPointer.anchoredPosition;
            _detailRightPointerBasePosition = _detailRightPointer.anchoredPosition;
        }

        private void CreateFeedRewardBadge(Transform parent, ItemDefinition definition, Vector2 anchorMin, Vector2 anchorMax)
        {
            Image badge = CreatePanel(parent, "FeedRewardBadge", new Color(0.27f, 0.49f, 0.27f, 0.98f), anchorMin, anchorMax);
            CreateOutlinedUiText(badge.transform, "Header", 19, FontStyle.Bold, TextAnchor.UpperCenter, new Vector2(0.06f, 0.72f), new Vector2(0.94f, 0.97f), new Color(0.96f, 0.94f, 0.86f, 1f), new Color(0.12f, 0.06f, 0.03f, 0.95f), new Vector2(1.5f, -1.5f)).text = "Feed";

            string iconResource = "stat_feed_icon";
            string fallbackLabel = "F";
            string valueText = $"+{GetDragonFeedPoints(definition)}";

            if (IsEnergyRestoreConsumable(definition))
            {
                iconResource = GetResourceUiSpriteResource(definition.restoreResource);
                fallbackLabel = GetResourceFallbackLabel(definition.restoreResource);
                valueText = FormatCompactCount(GetEnergyRestoreAmount(definition));
            }
            else if (IsCashOutResource(definition))
            {
                iconResource = GetResourceUiSpriteResource(definition.cashOutResource);
                fallbackLabel = GetResourceFallbackLabel(definition.cashOutResource);
                valueText = $"+{Mathf.Max(0, definition.cashOutAmount)}";
            }

            if (TryLoadUiSprite(iconResource, out Sprite rewardSprite))
            {
                CreateSpriteImage(badge.transform, "Icon", rewardSprite, new Vector2(0.22f, 0.25f), new Vector2(0.78f, 0.68f));
            }
            else
            {
                CreateOutlinedUiText(badge.transform, "IconFallback", 24, FontStyle.Bold, TextAnchor.MiddleCenter, new Vector2(0.2f, 0.26f), new Vector2(0.8f, 0.68f), Color.white, new Color(0.12f, 0.06f, 0.03f, 0.95f), new Vector2(1.5f, -1.5f)).text = fallbackLabel;
            }

            CreateOutlinedUiText(badge.transform, "Value", 23, FontStyle.Bold, TextAnchor.LowerCenter, new Vector2(0.06f, 0.04f), new Vector2(0.94f, 0.27f), new Color(0.96f, 1f, 0.9f, 1f), new Color(0.12f, 0.06f, 0.03f, 0.95f), new Vector2(2f, -2f)).text = valueText;
        }

        private void AnimateDetailTooltipPointers()
        {
            if (_detailLeftPointer == null || _detailRightPointer == null)
            {
                return;
            }

            if (_hud == null || _hud.itemDetailOverlay == null || !_hud.itemDetailOverlay.gameObject.activeSelf)
            {
                return;
            }

            float cycle = Mathf.Repeat(Time.unscaledTime, DetailPointerCycleSeconds);
            float offset = 0f;
            if (cycle > DetailPointerHoldSeconds)
            {
                float moveTime = cycle - DetailPointerHoldSeconds;
                if (moveTime <= DetailPointerBackSeconds)
                {
                    float t = Mathf.Clamp01(moveTime / DetailPointerBackSeconds);
                    offset = Mathf.SmoothStep(0f, DetailPointerTravelPixels, t);
                }
                else
                {
                    float forwardDuration = Mathf.Max(0.01f, DetailPointerCycleSeconds - DetailPointerHoldSeconds - DetailPointerBackSeconds);
                    float t = Mathf.Clamp01((moveTime - DetailPointerBackSeconds) / forwardDuration);
                    offset = Mathf.SmoothStep(DetailPointerTravelPixels, 0f, t);
                }
            }

            _detailLeftPointer.anchoredPosition = _detailLeftPointerBasePosition + new Vector2(-offset, 0f);
            _detailRightPointer.anchoredPosition = _detailRightPointerBasePosition + new Vector2(offset, 0f);
        }

        private void AnimateQuestNotifier()
        {
            if (_hud == null || _hud.bottomTabs == null)
            {
                return;
            }

            for (int i = 0; i < _hud.bottomTabs.Length; i++)
            {
                BottomMenuTabRefs tabRefs = _hud.bottomTabs[i];
                if (tabRefs == null || tabRefs.tab != BottomMenuTab.Quest || tabRefs.notifierRoot == null || !tabRefs.notifierRoot.gameObject.activeSelf)
                {
                    continue;
                }

                float cycle = Mathf.Repeat(Time.unscaledTime, QuestNotifierWigglePeriod);
                float normalized = Mathf.Clamp01(1f - Mathf.Abs(cycle - (QuestNotifierWiggleDuration * 0.5f)) / Mathf.Max(0.0001f, QuestNotifierWiggleDuration * 0.5f));
                float pulse = Mathf.Sin(cycle * 22f) * normalized;
                tabRefs.notifierRoot.localRotation = Quaternion.Euler(0f, 0f, pulse * QuestNotifierWiggleAngle);
            }
        }

        private bool IsQuestScreenVisible()
        {
            return _hud != null
                && _hud.questScreen != null
                && _hud.questScreen.root != null
                && _hud.questScreen.root.gameObject.activeInHierarchy;
        }

        private IEnumerator AnimateQuestTierTransition()
        {
            if (_hud == null || _hud.questScrollContent == null)
            {
                _questTierTransitionRoutine = null;
                yield break;
            }

            RectTransform content = _hud.questScrollContent;
            Canvas.ForceUpdateCanvases();
            LayoutRebuilder.ForceRebuildLayoutImmediate(content);

            float distance = GetQuestTransitionDistance();
            Vector2 exitStart = content.anchoredPosition;
            Vector2 exitEnd = exitStart + new Vector2(-distance, 0f);
            yield return AnimateQuestContentSlide(content, exitStart, exitEnd, QuestTierTransitionDuration, false);

            if (content == null)
            {
                _questTierTransitionRoutine = null;
                yield break;
            }

            RefreshQuestScreen();
            Canvas.ForceUpdateCanvases();
            LayoutRebuilder.ForceRebuildLayoutImmediate(content);

            Vector2 enterEnd = content.anchoredPosition;
            Vector2 enterStart = enterEnd + new Vector2(distance, 0f);
            content.anchoredPosition = enterStart;
            yield return AnimateQuestContentSlide(content, enterStart, enterEnd, QuestTierTransitionDuration, true);

            if (content != null)
            {
                content.anchoredPosition = enterEnd;
            }

            _questTierTransitionRoutine = null;
            RefreshHud();
        }

        private float GetQuestTransitionDistance()
        {
            if (_hud != null && _hud.questScroll != null && _hud.questScroll.viewport != null)
            {
                float viewportWidth = _hud.questScroll.viewport.rect.width;
                if (viewportWidth > 1f)
                {
                    return viewportWidth + 120f;
                }
            }

            return 1080f;
        }

        private static IEnumerator AnimateQuestContentSlide(RectTransform content, Vector2 from, Vector2 to, float duration, bool entering)
        {
            if (content == null)
            {
                yield break;
            }

            float t = 0f;
            float safeDuration = Mathf.Max(0.01f, duration);
            while (t < safeDuration)
            {
                t += Time.unscaledDeltaTime;
                float p = Mathf.Clamp01(t / safeDuration);
                float eased = entering
                    ? 1f - Mathf.Pow(1f - p, 3f)
                    : p * p;
                content.anchoredPosition = Vector2.LerpUnclamped(from, to, eased);
                yield return null;
            }

            if (content != null)
            {
                content.anchoredPosition = to;
            }
        }

        private void ClearUiChildren(RectTransform root)
        {
            if (root == null)
            {
                return;
            }

            for (int i = root.childCount - 1; i >= 0; i--)
            {
                Transform child = root.GetChild(i);
                child.SetParent(null, false);
                Destroy(child.gameObject);
            }
        }

        private static void ConfigureVerticalLayoutChild(RectTransform rect, float preferredHeight)
        {
            if (rect == null)
            {
                return;
            }

            rect.anchorMin = new Vector2(0f, 1f);
            rect.anchorMax = new Vector2(1f, 1f);
            rect.pivot = new Vector2(0.5f, 1f);
            rect.anchoredPosition = Vector2.zero;
            rect.sizeDelta = new Vector2(0f, preferredHeight);

            LayoutElement layout = rect.GetComponent<LayoutElement>();
            if (layout == null)
            {
                layout = rect.gameObject.AddComponent<LayoutElement>();
            }

            layout.minHeight = preferredHeight;
            layout.preferredHeight = preferredHeight;
            layout.flexibleHeight = 0f;
        }

        private BuildOffer[] GetBuildOffers()
        {
            return new[]
            {
                new BuildOffer
                {
                    itemId = "seed_table_1",
                    costResource = ResourceKind.Straw,
                    costAmount = 20
                },
                new BuildOffer
                {
                    itemId = "barn_1",
                    costResource = ResourceKind.Wood,
                    costAmount = 0
                },
                new BuildOffer
                {
                    itemId = "sapling_stand_1",
                    costResource = ResourceKind.Wood,
                    costAmount = 0
                },
                new BuildOffer
                {
                    itemId = "roost_1",
                    costResource = ResourceKind.Stone,
                    costAmount = 0
                },
                new BuildOffer
                {
                    itemId = "silo_1",
                    costResource = ResourceKind.Steel,
                    costAmount = 0
                }
            };
        }

        private void ShowBuildOfferInfo(BuildOffer offer, RectTransform sourceRect)
        {
            if (offer == null)
            {
                return;
            }

            if (_definitions.TryGetValue(offer.itemId, out ItemDefinition definition))
            {
                ShowUiFeedback(GetRectScreenCenter(sourceRect), definition.description, new Color(1f, 0.94f, 0.76f, 1f));
                return;
            }

            ShowUiFeedback(GetRectScreenCenter(sourceRect), "Build item info", new Color(1f, 0.94f, 0.76f, 1f));
        }

        private void TryPurchaseBuildOffer(BuildOffer offer, RectTransform sourceRect)
        {
            if (offer == null)
            {
                return;
            }

            if (!IsBuildOfferUnlocked(offer.itemId))
            {
                ShowUiFeedback(GetRectScreenCenter(sourceRect), "Finish quests to unlock this building", new Color(1f, 0.82f, 0.6f, 1f));
                return;
            }

            if (offer.costAmount > GetResourceAmount(offer.costResource))
            {
                ShowUiFeedback(GetRectScreenCenter(sourceRect), $"Need {offer.costAmount} {GetResourceDisplayName(offer.costResource)}", new Color(1f, 0.64f, 0.58f, 1f));
                return;
            }

            Vector2Int cell = FindFirstEmptyCell();
            if (cell.x < 0)
            {
                ShowUiFeedback(GetRectScreenCenter(sourceRect), "Not enough room on the board", new Color(1f, 0.76f, 0.44f, 1f));
                return;
            }

            SpendResource(offer.costResource, offer.costAmount);
            ItemInstance item = CreateItem(offer.itemId, cell, false);
            if (item == null)
            {
                RefundResource(offer.costResource, offer.costAmount);
                ShowUiFeedback(GetRectScreenCenter(sourceRect), "Build failed", new Color(1f, 0.64f, 0.58f, 1f));
                return;
            }

            OnQuestBuildPurchased(offer.itemId);
            SelectItem(item);
            StartCoroutine(AnimatePop(item.transform, item.baseScale, 1.16f));
            ShowUiFeedback(GetRectScreenCenter(sourceRect), "Placed on the board", new Color(0.8f, 1f, 0.72f, 1f));
            RefreshQuestScreen();
            RefreshHud();
            SaveState();
        }

        private void TryClaimFirstMailEntry(RectTransform sourceRect)
        {
            if (_mailQueue.Count <= 0)
            {
                ShowUiFeedback(GetRectScreenCenter(sourceRect), "Mailbox is empty", new Color(1f, 0.92f, 0.68f, 1f));
                return;
            }

            Vector2Int cell = FindFirstEmptyCell();
            if (cell.x < 0)
            {
                ShowUiFeedback(GetRectScreenCenter(sourceRect), "Not enough room on the board", new Color(1f, 0.76f, 0.44f, 1f));
                return;
            }

            MailEntry entry = _mailQueue[0];
            ItemInstance item = CreateItem(entry.itemId, cell, false);
            if (item == null)
            {
                ShowUiFeedback(GetRectScreenCenter(sourceRect), "Claim failed", new Color(1f, 0.64f, 0.58f, 1f));
                return;
            }

            _mailQueue.RemoveAt(0);
            SelectItem(item);
            StartCoroutine(AnimatePop(item.transform, item.baseScale, 1.16f));
            ShowUiFeedback(GetRectScreenCenter(sourceRect), "Reward claimed", new Color(0.8f, 1f, 0.72f, 1f));
            RefreshHud();
            SaveState();
        }

        private void EnqueueMailReward(string itemId)
        {
            if (!QueueMailRewardInternal(itemId))
            {
                return;
            }

            RefreshBottomUi();
            SaveState();
        }

        private bool QueueMailRewardInternal(string itemId)
        {
            if (string.IsNullOrWhiteSpace(itemId) || !_definitions.ContainsKey(itemId))
            {
                return false;
            }

            _mailQueue.Add(new MailEntry
            {
                itemId = itemId,
                receivedAtUnixSeconds = GetCurrentUnixTimeSeconds()
            });
            return true;
        }

        private ShopGemPack[] GetShopGemPacks()
        {
            return new[]
            {
                new ShopGemPack { gems = 75, priceLabel = "1.99" },
                new ShopGemPack { gems = 250, priceLabel = "4.99" },
                new ShopGemPack { gems = 600, priceLabel = "9.99" },
                new ShopGemPack { gems = 1300, priceLabel = "19.99" },
                new ShopGemPack { gems = 3300, priceLabel = "49.99" },
                new ShopGemPack { gems = 7000, priceLabel = "99.99" }
            };
        }

        private void ShowUiFeedback(Vector2 screenPosition, string message, Color color)
        {
            StartCoroutine(UiFeedback(screenPosition, message, color));
        }

        private IEnumerator UiFeedback(Vector2 screenPosition, string message, Color color)
        {
            if (_hud == null || _hud.canvas == null)
            {
                ShowFeedback(message, color);
                yield break;
            }

            RectTransform canvasRect = _hud.canvas.transform as RectTransform;
            if (canvasRect == null)
            {
                ShowFeedback(message, color);
                yield break;
            }

            GameObject root = new GameObject("UiFeedback");
            root.transform.SetParent(canvasRect, false);
            RectTransform rect = root.AddComponent<RectTransform>();
            rect.anchorMin = new Vector2(0.5f, 0.5f);
            rect.anchorMax = new Vector2(0.5f, 0.5f);
            rect.pivot = new Vector2(0.5f, 0.5f);

            if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(canvasRect, screenPosition, null, out Vector2 anchoredPosition))
            {
                anchoredPosition = Vector2.zero;
            }

            Vector2 start = anchoredPosition + new Vector2(0f, 36f);
            Vector2 end = start + new Vector2(0f, 46f);
            rect.anchoredPosition = start;
            rect.sizeDelta = new Vector2(540f, 96f);

            Text text = CreateOutlinedUiText(root.transform, "Message", 30, FontStyle.Bold, TextAnchor.MiddleCenter, new Vector2(0f, 0f), new Vector2(1f, 1f), color, new Color(0.08f, 0.03f, 0.02f, 0.96f), new Vector2(2.5f, -2.5f));
            text.text = message;
            Outline outline = text.GetComponent<Outline>();
            Color outlineColor = outline != null ? outline.effectColor : Color.clear;

            float duration = 0.86f;
            float t = 0f;
            while (t < duration)
            {
                t += Time.unscaledDeltaTime;
                float p = Mathf.Clamp01(t / duration);
                float eased = 1f - Mathf.Pow(1f - p, 3f);
                rect.anchoredPosition = Vector2.Lerp(start, end, eased);
                Color c = text.color;
                c.a = 1f - p;
                text.color = c;
                if (outline != null)
                {
                    outline.effectColor = new Color(outlineColor.r, outlineColor.g, outlineColor.b, 1f - p);
                }
                yield return null;
            }

            Destroy(root);
        }

        private Vector2 GetRectScreenCenter(RectTransform rect)
        {
            if (rect == null)
            {
                return new Vector2(Screen.width * 0.5f, Screen.height * 0.5f);
            }

            rect.GetWorldCorners(_uiRectCorners);
            Vector3 center = (_uiRectCorners[0] + _uiRectCorners[2]) * 0.5f;
            return RectTransformUtility.WorldToScreenPoint(null, center);
        }

        private void ShowFeedback(string message, Color color)
        {
            if (_hud == null || _hud.feedback == null)
            {
                return;
            }

            if (_feedbackRoutine != null)
            {
                StopCoroutine(_feedbackRoutine);
            }

            _feedbackRoutine = StartCoroutine(Feedback(message, color));
        }

        private IEnumerator Feedback(string message, Color color)
        {
            _hud.feedback.text = message;
            color.a = 1f;
            _hud.feedback.color = color;
            Outline outline = _hud.feedback.GetComponent<Outline>();
            Color outlineColor = outline != null ? outline.effectColor : Color.clear;
            if (outline != null)
            {
                outline.effectColor = new Color(outlineColor.r, outlineColor.g, outlineColor.b, 1f);
            }

            float duration = 0.7f;
            float t = 0f;
            while (t < duration)
            {
                t += Time.deltaTime;
                float p = Mathf.Clamp01(t / duration);
                Color c = _hud.feedback.color;
                c.a = 1f - p;
                _hud.feedback.color = c;
                if (outline != null)
                {
                    outline.effectColor = new Color(outlineColor.r, outlineColor.g, outlineColor.b, 1f - p);
                }
                yield return null;
            }

            _hud.feedback.text = string.Empty;
        }

        private void ShowWorldFeedback(Vector3 worldPosition, string message, Color color)
        {
            StartCoroutine(WorldFeedback(worldPosition, message, color));
        }

        private IEnumerator WorldFeedback(Vector3 worldPosition, string message, Color color)
        {
            GameObject root = new GameObject("WorldFeedback");
            root.transform.SetParent(transform);

            Vector3 start = worldPosition + new Vector3(0f, cellSize * 0.7f, 0f);
            Vector3 end = start + new Vector3(0f, cellSize * 0.35f, 0f);
            root.transform.position = start;
            List<TextMesh> popupTexts = CreateOutlinedTextMeshes(
                root.transform,
                message,
                58,
                0.052f,
                color,
                new Color(0.05f, 0.03f, 0.03f, 0.98f),
                cellSize * 0.026f,
                58,
                TextAnchor.MiddleCenter,
                TextAlignment.Center,
                FontStyle.Bold);

            float duration = 0.82f;
            float t = 0f;
            while (t < duration)
            {
                t += Time.deltaTime;
                float p = Mathf.Clamp01(t / duration);
                float eased = 1f - Mathf.Pow(1f - p, 3f);
                root.transform.position = Vector3.Lerp(start, end, eased);
                float alpha = 1f - p;
                for (int i = 0; i < popupTexts.Count; i++)
                {
                    if (popupTexts[i] == null)
                    {
                        continue;
                    }

                    Color textColor = popupTexts[i].color;
                    textColor.a = alpha;
                    popupTexts[i].color = textColor;
                }

                yield return null;
            }

            Destroy(root);
        }

        private ItemInstance TryGetItemAtScreen(Vector2 screenPos)
        {
            if (!TryScreenToCell(screenPos, out Vector2Int cell))
            {
                return null;
            }

            return GetItem(cell);
        }

        private bool TryScreenToCell(Vector2 screenPos, out Vector2Int cell)
        {
            Vector3 world = ScreenToWorld(screenPos);
            return TryWorldToCell(world, out cell);
        }

        private bool TryWorldToCell(Vector2 world, out Vector2Int cell)
        {
            Vector2 origin = GetBoardOrigin();
            float localX = (world.x - origin.x) / GetBoardColumnStep();
            float localY = (world.y - origin.y) / GetBoardRowStep();
            int x = Mathf.FloorToInt(localX + 0.5f);
            int y = Mathf.FloorToInt(localY + 0.5f);
            cell = new Vector2Int(x, y);

            if (!IsCellValid(cell))
            {
                return false;
            }

            Vector2 center = CellToWorld(cell);
            if (Mathf.Abs(world.x - center.x) > GetBoardColumnStep() * 0.5f || Mathf.Abs(world.y - center.y) > GetBoardRowStep() * 0.5f)
            {
                return false;
            }

            return true;
        }

        private Vector3 ScreenToWorld(Vector2 screenPos)
        {
            Vector3 screen = new Vector3(screenPos.x, screenPos.y, -_camera.transform.position.z);
            Vector3 world = _camera.ScreenToWorldPoint(screen);
            return new Vector3(world.x, world.y, 0f);
        }

        private Vector2 GetBoardOrigin()
        {
            return GetBoardOrigin(columns, rows);
        }

        private Vector2 GetBoardOrigin(int boardColumns, int boardRows)
        {
            float width = (boardColumns - 1) * GetBoardColumnStep();
            float height = (boardRows - 1) * GetBoardRowStep();
            return boardCenter - new Vector2(width * 0.5f, height * 0.5f);
        }

        private Vector2 CellToWorld(Vector2Int cell)
        {
            return CellToWorld(cell, columns, rows);
        }

        private Vector2 CellToWorld(Vector2Int cell, int boardColumns, int boardRows)
        {
            Vector2 origin = GetBoardOrigin(boardColumns, boardRows);
            return origin + new Vector2(cell.x * GetBoardColumnStep(), cell.y * GetBoardRowStep());
        }

        private float GetBoardColumnStep()
        {
            return cellSize * BoardColumnSpacingMultiplier;
        }

        private float GetBoardRowStep()
        {
            return cellSize * BoardRowSpacingMultiplier;
        }

        private ItemInstance GetItem(Vector2Int cell)
        {
            if (!IsCellValid(cell))
            {
                return null;
            }

            return _grid[cell.x, cell.y];
        }

        private bool IsCellValid(Vector2Int cell)
        {
            return cell.x >= 0 && cell.x < columns && cell.y >= 0 && cell.y < rows;
        }

        private ItemInstance FindFirstItem()
        {
            for (int y = 0; y < rows; y++)
            {
                for (int x = 0; x < columns; x++)
                {
                    if (_grid[x, y] != null)
                    {
                        return _grid[x, y];
                    }
                }
            }

            return null;
        }

        private Vector2Int FindFirstEmptyCell()
        {
            for (int y = 0; y < rows; y++)
            {
                for (int x = 0; x < columns; x++)
                {
                    if (_grid[x, y] == null)
                    {
                        return new Vector2Int(x, y);
                    }
                }
            }

            return new Vector2Int(-1, -1);
        }

        private void SaveState()
        {
            if (_suppressAutoSave)
            {
                return;
            }

            ClampResourcesToCaps();
            _lastSavedUnixSeconds = GetCurrentUnixTimeSeconds();

            SaveData data = new SaveData
            {
                version = SaveVersion,
                columns = columns,
                rows = rows,
                seeds = _seeds,
                water = _water,
                fertilizer = _fertilizer,
                straw = _straw,
                wood = _wood,
                stone = _stone,
                metal = _steel,
                plastic = _glass,
                steel = _steel,
                glass = _glass,
                dragonLevel = _dragonLevel,
                dragonXp = _dragonXp,
                seedTickTimer = _seedTickTimer,
                lastSavedUnixSeconds = _lastSavedUnixSeconds,
                selectedX = _selected != null ? _selected.cell.x : -1,
                selectedY = _selected != null ? _selected.cell.y : -1,
                questGeneratedChiliSeedCount = _questGeneratedChiliSeedCount,
                questMergeCount = _questMergeCount,
                questAnnaTapCount = _questAnnaTapCount,
                questFeedSeedCount = _questFeedSeedCount,
                questFeedHayCount = _questFeedHayCount,
                questChestOpenCount = _questChestOpenCount,
                questCrowDefeatCount = _questCrowDefeatCount,
                questBuiltBarnCount = _questBuiltBarnCount,
                questBuiltSaplingStandCount = _questBuiltSaplingStandCount,
                questHighestHayLevel = _questHighestHayLevel,
                questHighestChiliLevel = _questHighestChiliLevel,
                questHighestWatermelonLevel = _questHighestWatermelonLevel,
                questHighestSeedTableLevel = _questHighestSeedTableLevel,
                questHighestBarnLevel = _questHighestBarnLevel,
                questHighestSaplingStandLevel = _questHighestSaplingStandLevel,
                questHighestSaplingFriendLevel = _questHighestSaplingFriendLevel,
                questHighestRoosterLevel = _questHighestRoosterLevel,
                claimedQuestTaskKeys = new List<string>(),
                claimedQuestTiers = new List<int>(),
                unlockedBuildOfferIds = new List<string>(),
                items = new List<ItemSaveData>(),
                mailEntries = new List<MailEntrySaveData>()
            };

            for (int y = 0; y < rows; y++)
            {
                for (int x = 0; x < columns; x++)
                {
                    ItemInstance item = _grid[x, y];
                    if (item == null)
                    {
                        continue;
                    }

                    data.items.Add(new ItemSaveData { id = item.definition.id, x = x, y = y });
                }
            }

            for (int i = 0; i < _mailQueue.Count; i++)
            {
                MailEntry mailEntry = _mailQueue[i];
                if (mailEntry == null || string.IsNullOrWhiteSpace(mailEntry.itemId))
                {
                    continue;
                }

                data.mailEntries.Add(new MailEntrySaveData
                {
                    itemId = mailEntry.itemId,
                    receivedAtUnixSeconds = mailEntry.receivedAtUnixSeconds
                });
            }

            foreach (string taskKey in _claimedQuestTaskKeys)
            {
                if (!string.IsNullOrWhiteSpace(taskKey))
                {
                    data.claimedQuestTaskKeys.Add(taskKey);
                }
            }

            foreach (int tier in _claimedQuestTierRewards)
            {
                data.claimedQuestTiers.Add(tier);
            }

            foreach (string unlockedOfferId in _unlockedBuildOfferIds)
            {
                if (!string.IsNullOrWhiteSpace(unlockedOfferId))
                {
                    data.unlockedBuildOfferIds.Add(unlockedOfferId);
                }
            }

            string json = JsonUtility.ToJson(data);
            PlayerPrefs.SetString(SaveKey, json);
            PlayerPrefs.Save();
        }

        private SaveData TryLoadSaveData()
        {
            if (!PlayerPrefs.HasKey(SaveKey))
            {
                return null;
            }

            string json = PlayerPrefs.GetString(SaveKey);
            if (string.IsNullOrWhiteSpace(json))
            {
                return null;
            }

            try
            {
                SaveData parsed = JsonUtility.FromJson<SaveData>(json);
                if (parsed == null || parsed.columns <= 0 || parsed.rows <= 0)
                {
                    return null;
                }

                return parsed;
            }
            catch
            {
                return null;
            }
        }

        private HudRefs BuildHud()
        {
            GameObject canvasGo = new GameObject("HUDCanvas");
            Canvas canvas = canvasGo.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            GraphicRaycaster raycaster = canvasGo.AddComponent<GraphicRaycaster>();
            CanvasScaler scaler = canvasGo.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1080f, 1920f);
            scaler.matchWidthOrHeight = 1f;

            Image topPanel = CreatePanel(canvas.transform, "TopPanel", new Color(1f, 1f, 1f, 0f), new Vector2(0.02f, 0.8f), new Vector2(0.98f, 0.99f), false);
            topPanel.raycastTarget = false;
            Image currencyRow = CreatePanel(topPanel.transform, "CurrencyRow", new Color(1f, 1f, 1f, 0f), new Vector2(0f, 0.7f), new Vector2(1f, 0.99f), false);
            currencyRow.raycastTarget = false;

            Image tooltipTailShadow = CreatePanel(topPanel.transform, "TooltipTailShadow", HudBubbleFrameColor, new Vector2(0.472f, 0.015f), new Vector2(0.528f, 0.14f));
            tooltipTailShadow.rectTransform.localRotation = Quaternion.Euler(0f, 0f, 45f);
            Image tooltipTail = CreatePanel(topPanel.transform, "TooltipTail", HudBubbleFillColor, new Vector2(0.482f, 0.032f), new Vector2(0.518f, 0.13f));
            tooltipTail.rectTransform.localRotation = Quaternion.Euler(0f, 0f, 45f);
            Image tooltipFrame = CreatePanel(topPanel.transform, "TooltipFrame", HudBubbleFrameColor, new Vector2(0.19f, 0.09f), new Vector2(0.81f, 0.63f));
            Image tooltipPanel = CreatePanel(tooltipFrame.transform, "TooltipPanel", HudBubbleFillColor, new Vector2(0.012f, 0.06f), new Vector2(0.988f, 0.94f));

            Text title = CreateText(tooltipPanel.transform, "Title", 29, FontStyle.Bold, TextAnchor.UpperLeft, new Vector2(0.045f, 0.65f), new Vector2(0.58f, 0.95f));
            Text description = CreateText(tooltipPanel.transform, "Description", 23, FontStyle.Normal, TextAnchor.UpperLeft, new Vector2(0.045f, 0.36f), new Vector2(0.62f, 0.64f));
            Text stats = CreateText(tooltipPanel.transform, "Stats", 20, FontStyle.Bold, TextAnchor.LowerLeft, new Vector2(0.045f, 0.16f), new Vector2(0.62f, 0.32f));
            Text meta = CreateText(tooltipPanel.transform, "Meta", 18, FontStyle.Italic, TextAnchor.LowerLeft, new Vector2(0.045f, 0.04f), new Vector2(0.62f, 0.15f));
            title.color = HudBubbleTextColor;
            description.color = HudBubbleTextColor;
            stats.color = HudBubbleTextColor;
            meta.color = HudBubbleTextColor;
            Button tooltipInfoButton = CreateMiniIconButton(tooltipPanel.transform, "SelectedInfoButton", "i", new Vector2(0.58f, 0.66f), new Vector2(0.65f, 0.92f));
            tooltipInfoButton.gameObject.SetActive(false);
            HudStatCardRefs[] statCards = new HudStatCardRefs[3];
            statCards[0] = CreateHudStatCard(tooltipPanel.transform, "StatCardA", new Vector2(0.68f, 0.1f), new Vector2(0.776f, 0.86f));
            statCards[1] = CreateHudStatCard(tooltipPanel.transform, "StatCardB", new Vector2(0.782f, 0.1f), new Vector2(0.878f, 0.86f));
            statCards[2] = CreateHudStatCard(tooltipPanel.transform, "StatCardC", new Vector2(0.884f, 0.1f), new Vector2(0.98f, 0.86f));
            Image growthBonusRow = CreatePanel(tooltipPanel.transform, "GrowthBonusRow", new Color(0.28f, 0.21f, 0.12f, 0.88f), new Vector2(0.61f, 0.08f), new Vector2(0.98f, 0.3f));
            Image growthBonusIconFrame = CreatePanel(growthBonusRow.transform, "IconFrame", new Color(0.2f, 0.15f, 0.08f, 0.96f), new Vector2(0.05f, 0.16f), new Vector2(0.24f, 0.84f));
            if (_seedPopupSprite != null)
            {
                CreateSpriteImage(growthBonusIconFrame.transform, "Icon", _seedPopupSprite, new Vector2(0.12f, 0.12f), new Vector2(0.88f, 0.88f));
            }
            else
            {
                Text growthBonusFallback = CreateText(growthBonusIconFrame.transform, "IconFallback", 22, FontStyle.Bold, TextAnchor.MiddleCenter, new Vector2(0f, 0f), new Vector2(1f, 1f));
                growthBonusFallback.text = "S";
                growthBonusFallback.color = new Color(0.1f, 0.12f, 0.16f, 1f);
            }

            Text growthBonusText = CreateText(growthBonusRow.transform, "Value", 30, FontStyle.Bold, TextAnchor.MiddleLeft, new Vector2(0.29f, 0.12f), new Vector2(0.95f, 0.88f));
            growthBonusText.text = "+1";
            growthBonusRow.gameObject.SetActive(false);
            CurrencyBarRefs seeds = CreateCurrencyBar(currencyRow.transform, "SeedsBar", "currency_seed_icon", "S", HudCurrencySeedsFillColor, new Vector2(0.02f, 0.08f), new Vector2(0.32f, 0.92f));
            CurrencyBarRefs water = CreateCurrencyBar(currencyRow.transform, "WaterBar", "currency_water_icon", "W", HudCurrencyWaterFillColor, new Vector2(0.35f, 0.08f), new Vector2(0.65f, 0.92f));
            CurrencyBarRefs fertilizer = CreateCurrencyBar(currencyRow.transform, "FertilizerBar", "currency_fertilizer_icon", "F", HudCurrencyFertilizerFillColor, new Vector2(0.68f, 0.08f), new Vector2(0.98f, 0.92f));
            Text feedback = CreateText(canvas.transform, "Feedback", 40, FontStyle.Bold, TextAnchor.MiddleCenter, new Vector2(0.18f, 0.77f), new Vector2(0.82f, 0.82f));
            feedback.color = new Color(1f, 1f, 1f, 0f);
            ApplyUiOutline(feedback, new Color(0.06f, 0.04f, 0.02f, 0.95f), new Vector2(3f, -3f));

            float bottomMenuRatio = Mathf.Clamp01(GetBottomMenuTotalPixels() / Mathf.Max(1f, Screen.height));
            Image bottomMenuRoot = CreatePanel(canvas.transform, "BottomMenuRoot", new Color(0.17f, 0.06f, 0.12f, 0.96f), new Vector2(0.02f, 0f), new Vector2(0.98f, bottomMenuRatio));
            CreatePanel(bottomMenuRoot.transform, "TopAccent", new Color(0.92f, 0.72f, 0.28f, 0.72f), new Vector2(0.015f, 0.965f), new Vector2(0.985f, 0.99f), false);

            BottomMenuTabRefs[] bottomTabs = new BottomMenuTabRefs[5];
            bottomTabs[0] = CreateBottomMenuTabButton(bottomMenuRoot.transform, BottomMenuTab.Shop, "Shop", "menu_shop_icon", new Vector2(0.01f, 0f), new Vector2(0.198f, 1f));
            bottomTabs[1] = CreateBottomMenuTabButton(bottomMenuRoot.transform, BottomMenuTab.Build, "Build", "menu_build_icon", new Vector2(0.202f, 0f), new Vector2(0.39f, 1f));
            bottomTabs[2] = CreateBottomMenuTabButton(bottomMenuRoot.transform, BottomMenuTab.Mail, "Mail", "menu_mail_icon", new Vector2(0.394f, 0f), new Vector2(0.582f, 1f), false, true);
            bottomTabs[3] = CreateBottomMenuTabButton(bottomMenuRoot.transform, BottomMenuTab.Quest, "Quest", "menu_quest_icon", new Vector2(0.586f, 0f), new Vector2(0.774f, 1f));
            bottomTabs[4] = CreateBottomMenuTabButton(bottomMenuRoot.transform, BottomMenuTab.Tech, "Tech", "menu_tech_icon", new Vector2(0.778f, 0f), new Vector2(0.99f, 1f));

            Image bottomScreenRoot = CreatePanel(canvas.transform, "BottomScreenRoot", BottomScreenPanelColor, new Vector2(0.02f, BottomScreenBottomAnchor), new Vector2(0.98f, BottomScreenTopAnchor));
            bottomScreenRoot.gameObject.SetActive(false);
            bottomScreenRoot.rectTransform.SetAsLastSibling();

            ScreenRefs shopScreen = CreateBottomScreenShell(bottomScreenRoot.transform, "ShopScreen", "Gem Packs", out RectTransform shopContent, out Button shopCloseButton);
            ScreenRefs mailScreen = CreateBottomScreenShell(bottomScreenRoot.transform, "MailScreen", "Mail", out RectTransform mailContent, out Button mailCloseButton);
            ScreenRefs questScreen = CreateBottomScreenShell(bottomScreenRoot.transform, "QuestScreen", "Quests", out RectTransform questContent, out Button questCloseButton);

            float buildRibbonTotalPixels = Mathf.Max(1f, GetBuildRibbonTotalPixels());
            float buildRibbonRatio = Mathf.Clamp01(buildRibbonTotalPixels / Mathf.Max(1f, Screen.height));
            float buildRibbonFooterShare = Mathf.Clamp01(GetBuildRibbonFooterTotalPixels() / buildRibbonTotalPixels);
            float buildRibbonResourceShare = Mathf.Clamp01(BuildRibbonResourceHeightPixels / buildRibbonTotalPixels);
            float buildRibbonOffersMin = buildRibbonFooterShare + 0.015f;
            float buildRibbonOffersMax = 1f - buildRibbonResourceShare - 0.02f;
            float buildRibbonResourceMin = 1f - buildRibbonResourceShare;

            Image buildRibbonRoot = CreatePanel(canvas.transform, "BuildRibbonRoot", BottomScreenPanelColor, new Vector2(0.02f, 0f), new Vector2(0.98f, buildRibbonRatio));
            buildRibbonRoot.gameObject.SetActive(false);
            buildRibbonRoot.rectTransform.SetAsLastSibling();
            CreatePanel(buildRibbonRoot.transform, "Inset", BottomScreenInsetColor, new Vector2(0.015f, 0.015f), new Vector2(0.985f, 0.985f));
            CreatePanel(buildRibbonRoot.transform, "TopAccent", new Color(0.96f, 0.78f, 0.3f, 0.28f), new Vector2(0.02f, 0.972f), new Vector2(0.98f, 0.99f), false);

            ScrollRect shopScroll = CreateVerticalScrollArea(shopContent, "ShopScrollArea", out RectTransform shopScrollContent);
            GridLayoutGroup gemGrid = shopScrollContent.gameObject.AddComponent<GridLayoutGroup>();
            gemGrid.cellSize = new Vector2(250f, 280f);
            gemGrid.spacing = new Vector2(16f, 18f);
            gemGrid.constraint = GridLayoutGroup.Constraint.FixedColumnCount;
            gemGrid.constraintCount = 3;
            gemGrid.startAxis = GridLayoutGroup.Axis.Horizontal;
            gemGrid.childAlignment = TextAnchor.UpperCenter;
            gemGrid.padding = new RectOffset(8, 8, 6, 24);
            ContentSizeFitter gemGridFitter = shopScrollContent.gameObject.AddComponent<ContentSizeFitter>();
            gemGridFitter.verticalFit = ContentSizeFitter.FitMode.PreferredSize;
            for (int i = 0; i < GetShopGemPacks().Length; i++)
            {
                ShopGemPack pack = GetShopGemPacks()[i];
                CreateGemPackCard(shopScrollContent, pack);
            }

            Image buildResourceRow = CreatePanel(buildRibbonRoot.transform, "BuildResourceRow", new Color(0.33f, 0.2f, 0.12f, 0.98f), new Vector2(0.02f, buildRibbonResourceMin), new Vector2(0.98f, 0.965f));
            Text straw = CreateBuildResourceChip(buildResourceRow.transform, "Straw", "currency_straw_icon", new Vector2(0.01f, 0.08f), new Vector2(0.196f, 0.92f));
            Text wood = CreateBuildResourceChip(buildResourceRow.transform, "Wood", "currency_wood_icon", new Vector2(0.204f, 0.08f), new Vector2(0.39f, 0.92f));
            Text stone = CreateBuildResourceChip(buildResourceRow.transform, "Stone", "currency_stone_icon", new Vector2(0.398f, 0.08f), new Vector2(0.584f, 0.92f));
            Text steel = CreateBuildResourceChip(buildResourceRow.transform, "Steel", "currency_steel_icon", new Vector2(0.592f, 0.08f), new Vector2(0.778f, 0.92f));
            Text glass = CreateBuildResourceChip(buildResourceRow.transform, "Glass", "currency_glass_icon", new Vector2(0.786f, 0.08f), new Vector2(0.99f, 0.92f));

            Image buildOffersPanel = CreatePanel(buildRibbonRoot.transform, "BuildOffersPanel", new Color(0.29f, 0.16f, 0.1f, 0.95f), new Vector2(0.02f, buildRibbonOffersMin), new Vector2(0.98f, buildRibbonOffersMax));
            ScrollRect buildOffersScroll = CreateHorizontalScrollArea(buildOffersPanel.transform, "BuildOffersScroll", out RectTransform buildOffersContent);
            Text buildEmptyText = CreateOutlinedUiText(buildOffersPanel.transform, "EmptyText", 28, FontStyle.Bold, TextAnchor.MiddleCenter, new Vector2(0.08f, 0.22f), new Vector2(0.92f, 0.78f), new Color(0.98f, 0.92f, 0.82f, 0.88f), new Color(0.12f, 0.06f, 0.03f, 0.92f), new Vector2(2f, -2f));
            buildEmptyText.text = "Unlock buildings from quests";
            HorizontalLayoutGroup buildOffersLayout = buildOffersContent.gameObject.AddComponent<HorizontalLayoutGroup>();
            buildOffersLayout.spacing = 18f;
            buildOffersLayout.padding = new RectOffset(10, 18, 8, 12);
            buildOffersLayout.childAlignment = TextAnchor.MiddleLeft;
            buildOffersLayout.childControlWidth = false;
            buildOffersLayout.childControlHeight = false;
            buildOffersLayout.childForceExpandWidth = false;
            buildOffersLayout.childForceExpandHeight = false;
            ContentSizeFitter buildOffersFitter = buildOffersContent.gameObject.AddComponent<ContentSizeFitter>();
            buildOffersFitter.horizontalFit = ContentSizeFitter.FitMode.PreferredSize;
            buildOffersFitter.verticalFit = ContentSizeFitter.FitMode.PreferredSize;
            buildEmptyText.rectTransform.SetAsLastSibling();

            BuildOffer[] buildOffers = GetBuildOffers();
            BuildOfferRefs[] buildOfferRefs = new BuildOfferRefs[buildOffers.Length];
            for (int i = 0; i < buildOffers.Length; i++)
            {
                buildOfferRefs[i] = CreateBuildRibbonOfferCard(buildOffersContent, buildOffers[i]);
            }

            Image buildRibbonFooter = CreatePanel(buildRibbonRoot.transform, "BuildRibbonFooter", new Color(0.3f, 0.14f, 0.1f, 0.98f), new Vector2(0.02f, 0.015f), new Vector2(0.98f, buildRibbonFooterShare));
            Button buildRibbonCloseButton = CreateFooterCloseButton(buildRibbonFooter.transform, "CloseButton", new Vector2(0.01f, 0.12f), new Vector2(0.16f, 0.9f));
            CreatePanel(buildRibbonFooter.transform, "FutureActionReserve", new Color(0.24f, 0.1f, 0.08f, 0.88f), new Vector2(0.84f, 0.12f), new Vector2(0.99f, 0.9f));

            Text mailQueueText = CreateOutlinedUiText(mailContent, "QueueLabel", 30, FontStyle.Bold, TextAnchor.UpperLeft, new Vector2(0.04f, 0.88f), new Vector2(0.96f, 0.98f), BottomMenuTabLabelColor, new Color(0.12f, 0.06f, 0.03f, 0.95f), new Vector2(2f, -2f));
            Button mailEntryButton = CreateOfferCard(mailContent, "MailEntryCard", "Mailbox is empty", "Rewards will stack here in FIFO order.", "Tap oldest reward to claim", out Image mailEntryIcon, out Text mailEntryMeta);
            Image mailQueueStripPanel = CreatePanel(mailContent.transform, "MailQueueStrip", new Color(0.23f, 0.12f, 0.08f, 0.96f), new Vector2(0.05f, 0.03f), new Vector2(0.95f, 0.15f));
            ScrollRect mailQueueScroll = CreateHorizontalScrollArea(mailQueueStripPanel.transform, "MailQueueScroll", out RectTransform mailQueueStripContent);
            mailQueueScroll.scrollSensitivity = 28f;
            HorizontalLayoutGroup mailQueueLayout = mailQueueStripContent.gameObject.AddComponent<HorizontalLayoutGroup>();
            mailQueueLayout.spacing = 10f;
            mailQueueLayout.padding = new RectOffset(10, 10, 8, 8);
            mailQueueLayout.childAlignment = TextAnchor.MiddleLeft;
            mailQueueLayout.childControlWidth = false;
            mailQueueLayout.childControlHeight = false;
            mailQueueLayout.childForceExpandWidth = false;
            mailQueueLayout.childForceExpandHeight = false;
            ContentSizeFitter mailQueueFitter = mailQueueStripContent.gameObject.AddComponent<ContentSizeFitter>();
            mailQueueFitter.horizontalFit = ContentSizeFitter.FitMode.PreferredSize;
            mailQueueFitter.verticalFit = ContentSizeFitter.FitMode.PreferredSize;
            mailQueueStripPanel.gameObject.SetActive(false);
            Text mailEmptyText = CreateOutlinedUiText(mailContent, "MailEmptyText", 28, FontStyle.Bold, TextAnchor.MiddleCenter, new Vector2(0.08f, 0.22f), new Vector2(0.92f, 0.4f), new Color(0.96f, 0.92f, 0.8f, 0.82f), new Color(0.12f, 0.06f, 0.03f, 0.92f), new Vector2(2f, -2f));
            mailEmptyText.text = "No rewards yet";
            mailEntryIcon.color = new Color(0.36f, 0.3f, 0.22f, 0.28f);

            ScrollRect questScroll = CreateVerticalScrollArea(questContent, "QuestScroll", out RectTransform questScrollContent);
            VerticalLayoutGroup questLayout = questScrollContent.gameObject.AddComponent<VerticalLayoutGroup>();
            questLayout.spacing = 18f;
            questLayout.padding = new RectOffset(8, 8, 10, 24);
            questLayout.childControlWidth = true;
            questLayout.childControlHeight = true;
            questLayout.childForceExpandWidth = true;
            questLayout.childForceExpandHeight = false;
            ContentSizeFitter questFitter = questScrollContent.gameObject.AddComponent<ContentSizeFitter>();
            questFitter.verticalFit = ContentSizeFitter.FitMode.PreferredSize;

            for (int i = 0; i < bottomTabs.Length; i++)
            {
                BottomMenuTabRefs tabRefs = bottomTabs[i];
                if (tabRefs == null || tabRefs.button == null)
                {
                    continue;
                }

                BottomMenuTab tab = tabRefs.tab;
                tabRefs.button.onClick.AddListener(() => HandleBottomTabPressed(tab, tabRefs.background.rectTransform));
            }

            if (shopCloseButton != null)
            {
                shopCloseButton.onClick.AddListener(CloseBottomScreen);
            }

            if (mailCloseButton != null)
            {
                mailCloseButton.onClick.AddListener(CloseBottomScreen);
            }

            if (questCloseButton != null)
            {
                questCloseButton.onClick.AddListener(CloseBottomScreen);
            }

            if (buildRibbonCloseButton != null)
            {
                buildRibbonCloseButton.onClick.AddListener(CloseBottomScreen);
            }

            for (int i = 0; i < buildOfferRefs.Length; i++)
            {
                BuildOfferRefs refs = buildOfferRefs[i];
                if (refs == null)
                {
                    continue;
                }

                if (refs.purchaseButton != null)
                {
                    refs.purchaseButton.onClick.AddListener(() => TryPurchaseBuildOffer(refs.offer, refs.card));
                }

                if (refs.infoButton != null)
                {
                    refs.infoButton.onClick.AddListener(() => ShowBuildOfferInfo(refs.offer, refs.infoButton.GetComponent<RectTransform>()));
                }
            }

            if (mailEntryButton != null)
            {
                mailEntryButton.onClick.AddListener(() => TryClaimFirstMailEntry(mailEntryButton.GetComponent<RectTransform>()));
            }

            if (tooltipInfoButton != null)
            {
                tooltipInfoButton.onClick.AddListener(ShowSelectedItemDetailTooltip);
            }

            Image levelUpOverlay = CreatePanel(canvas.transform, "LevelUpOverlay", new Color(0.06f, 0.07f, 0.08f, 0.74f), new Vector2(0f, 0f), new Vector2(1f, 1f), false);
            CanvasGroup levelUpOverlayGroup = levelUpOverlay.gameObject.AddComponent<CanvasGroup>();
            levelUpOverlayGroup.alpha = 0f;
            levelUpOverlay.rectTransform.SetAsLastSibling();
            levelUpOverlay.gameObject.SetActive(false);

            Image levelUpCard = CreatePanel(levelUpOverlay.transform, "LevelUpCard", new Color(0.27f, 0.19f, 0.1f, 0.97f), new Vector2(0.11f, 0.34f), new Vector2(0.89f, 0.68f));
            CreatePanel(levelUpCard.transform, "CardGlow", new Color(0.88f, 0.72f, 0.36f, 0.2f), new Vector2(0.02f, 0.03f), new Vector2(0.98f, 0.97f));
            Text levelUpTitle = CreateText(levelUpCard.transform, "Title", 48, FontStyle.Bold, TextAnchor.MiddleCenter, new Vector2(0.08f, 0.66f), new Vector2(0.92f, 0.9f));
            Text levelUpBodyPrimary = CreateText(levelUpCard.transform, "BodyPrimary", 34, FontStyle.Bold, TextAnchor.MiddleCenter, new Vector2(0.08f, 0.46f), new Vector2(0.92f, 0.66f));
            Text levelUpBodySecondary = CreateText(levelUpCard.transform, "BodySecondary", 31, FontStyle.Normal, TextAnchor.MiddleCenter, new Vector2(0.08f, 0.25f), new Vector2(0.92f, 0.47f));
            Text levelUpFooter = CreateText(levelUpCard.transform, "Footer", 28, FontStyle.Italic, TextAnchor.MiddleCenter, new Vector2(0.08f, 0.08f), new Vector2(0.92f, 0.22f));
            levelUpTitle.color = new Color(1f, 0.93f, 0.68f, 1f);
            levelUpBodyPrimary.color = new Color(0.96f, 0.98f, 0.92f, 1f);
            levelUpBodySecondary.color = new Color(0.9f, 0.92f, 0.86f, 1f);
            levelUpFooter.color = new Color(0.88f, 0.83f, 0.66f, 0.42f);

            Image infoOverlay = CreatePanel(canvas.transform, "QuestInfoOverlay", new Color(0.05f, 0.04f, 0.04f, 0.78f), new Vector2(0f, 0f), new Vector2(1f, 1f), false);
            infoOverlay.gameObject.SetActive(false);
            Image infoCard = CreatePanel(infoOverlay.transform, "QuestInfoCard", new Color(0.31f, 0.18f, 0.11f, 0.98f), new Vector2(0.08f, 0.16f), new Vector2(0.92f, 0.84f));
            Text infoTitle = CreateOutlinedUiText(infoCard.transform, "Title", 38, FontStyle.Bold, TextAnchor.MiddleCenter, new Vector2(0.08f, 0.82f), new Vector2(0.92f, 0.94f), new Color(1f, 0.94f, 0.76f, 1f), new Color(0.14f, 0.06f, 0.03f, 0.98f), new Vector2(3f, -3f));
            Text infoBody = CreateOutlinedUiText(infoCard.transform, "Body", 28, FontStyle.Normal, TextAnchor.UpperLeft, new Vector2(0.08f, 0.18f), new Vector2(0.92f, 0.76f), new Color(0.97f, 0.94f, 0.88f, 1f), new Color(0.12f, 0.06f, 0.03f, 0.92f), new Vector2(2f, -2f));
            Button infoCloseButton = CreateFooterCloseButton(infoCard.transform, "CloseButton", new Vector2(0.08f, 0.04f), new Vector2(0.3f, 0.14f));
            if (infoCloseButton != null)
            {
                infoCloseButton.onClick.AddListener(HideQuestInfoPopup);
            }
            Button infoOverlayDismiss = infoOverlay.gameObject.AddComponent<Button>();
            infoOverlayDismiss.transition = Selectable.Transition.None;
            infoOverlayDismiss.onClick.AddListener(HideQuestInfoPopup);
            infoCard.transform.SetAsLastSibling();

            Image itemDetailOverlay = CreatePanel(canvas.transform, "ItemDetailOverlay", new Color(0.05f, 0.04f, 0.04f, 0.78f), new Vector2(0f, 0f), new Vector2(1f, 1f), false);
            itemDetailOverlay.gameObject.SetActive(false);
            itemDetailOverlay.rectTransform.SetAsLastSibling();
            Image itemDetailHeader = CreatePanel(itemDetailOverlay.transform, "HeaderCard", new Color(0.31f, 0.18f, 0.11f, 0.98f), new Vector2(0.08f, 0.77f), new Vector2(0.92f, 0.95f));
            Text itemDetailTitle = CreateOutlinedUiText(itemDetailHeader.transform, "Title", 34, FontStyle.Bold, TextAnchor.MiddleCenter, new Vector2(0.08f, 0.54f), new Vector2(0.92f, 0.9f), new Color(1f, 0.94f, 0.56f, 1f), new Color(0.14f, 0.06f, 0.03f, 0.98f), new Vector2(2.5f, -2.5f));
            Text itemDetailBody = CreateOutlinedUiText(itemDetailHeader.transform, "Body", 23, FontStyle.Normal, TextAnchor.UpperCenter, new Vector2(0.08f, 0.14f), new Vector2(0.92f, 0.54f), new Color(0.97f, 0.94f, 0.88f, 1f), new Color(0.12f, 0.06f, 0.03f, 0.92f), new Vector2(1.5f, -1.5f));
            Image itemDetailEvolutionPanel = CreatePanel(itemDetailOverlay.transform, "EvolutionPanel", new Color(0.24f, 0.12f, 0.08f, 0.92f), new Vector2(0.19f, 0.24f), new Vector2(0.81f, 0.72f));
            VerticalLayoutGroup itemDetailLayout = itemDetailEvolutionPanel.gameObject.AddComponent<VerticalLayoutGroup>();
            itemDetailLayout.spacing = 10f;
            itemDetailLayout.padding = new RectOffset(12, 12, 12, 12);
            itemDetailLayout.childControlWidth = true;
            itemDetailLayout.childControlHeight = true;
            itemDetailLayout.childForceExpandWidth = true;
            itemDetailLayout.childForceExpandHeight = false;
            Button itemDetailCloseButton = CreateFooterCloseButton(itemDetailOverlay.transform, "CloseButton", new Vector2(0.06f, 0.035f), new Vector2(0.24f, 0.105f));
            if (itemDetailCloseButton != null)
            {
                itemDetailCloseButton.onClick.AddListener(HideItemDetailTooltip);
            }
            Button itemDetailOverlayDismiss = itemDetailOverlay.gameObject.AddComponent<Button>();
            itemDetailOverlayDismiss.transition = Selectable.Transition.None;
            itemDetailOverlayDismiss.onClick.AddListener(HideItemDetailTooltip);
            itemDetailHeader.transform.SetAsLastSibling();
            itemDetailEvolutionPanel.transform.SetAsLastSibling();
            if (itemDetailCloseButton != null)
            {
                itemDetailCloseButton.transform.SetAsLastSibling();
            }

            Image energyRestoreOverlay = CreatePanel(canvas.transform, "EnergyRestoreOverflowOverlay", new Color(0.05f, 0.04f, 0.04f, 0.78f), new Vector2(0f, 0f), new Vector2(1f, 1f), false);
            energyRestoreOverlay.gameObject.SetActive(false);
            energyRestoreOverlay.rectTransform.SetAsLastSibling();
            Image energyRestoreCard = CreatePanel(energyRestoreOverlay.transform, "Card", new Color(0.32f, 0.19f, 0.12f, 0.98f), new Vector2(0.12f, 0.31f), new Vector2(0.88f, 0.7f));
            CreatePanel(energyRestoreCard.transform, "Inset", new Color(0.2f, 0.1f, 0.08f, 0.22f), new Vector2(0.02f, 0.03f), new Vector2(0.98f, 0.97f));
            Sprite overflowDragonSprite = _dragonFeedSprite != null ? _dragonFeedSprite : (_dragonIdleSprite != null ? _dragonIdleSprite : _solidSprite);
            CreateSpriteImage(energyRestoreCard.transform, "Dragon", overflowDragonSprite, new Vector2(0.29f, 0.57f), new Vector2(0.71f, 1.18f));
            Text energyRestoreTitle = CreateOutlinedUiText(energyRestoreCard.transform, "Title", 40, FontStyle.Bold, TextAnchor.MiddleCenter, new Vector2(0.08f, 0.58f), new Vector2(0.92f, 0.78f), new Color(1f, 0.94f, 0.72f, 1f), new Color(0.14f, 0.06f, 0.03f, 0.98f), new Vector2(3f, -3f));
            energyRestoreTitle.text = "Are you sure?";
            Text energyRestoreBody = CreateOutlinedUiText(energyRestoreCard.transform, "Body", 26, FontStyle.Normal, TextAnchor.UpperCenter, new Vector2(0.08f, 0.29f), new Vector2(0.92f, 0.58f), new Color(0.97f, 0.94f, 0.88f, 1f), new Color(0.12f, 0.06f, 0.03f, 0.92f), new Vector2(2f, -2f));
            energyRestoreBody.text = "Feeding this barrel would waste some resources. Spend resources first or continue anyway.";
            Image energyRestoreFeedButtonImage = CreatePanel(energyRestoreCard.transform, "FeedAnywayButton", new Color(0.23f, 0.59f, 0.34f, 0.98f), new Vector2(0.25f, 0.13f), new Vector2(0.75f, 0.29f));
            Button energyRestoreFeedButton = energyRestoreFeedButtonImage.gameObject.AddComponent<Button>();
            energyRestoreFeedButton.transition = Selectable.Transition.None;
            CreateOutlinedUiText(energyRestoreFeedButtonImage.transform, "Label", 30, FontStyle.Bold, TextAnchor.MiddleCenter, Vector2.zero, Vector2.one, Color.white, new Color(0.09f, 0.05f, 0.03f, 0.96f), new Vector2(2f, -2f)).text = "Feed Anyway";
            Button energyRestoreCloseButton = CreateFooterCloseButton(energyRestoreOverlay.transform, "CloseButton", new Vector2(0.06f, 0.035f), new Vector2(0.24f, 0.105f));
            if (energyRestoreFeedButton != null)
            {
                energyRestoreFeedButton.onClick.AddListener(ConfirmEnergyRestoreOverflowFeed);
            }
            if (energyRestoreCloseButton != null)
            {
                energyRestoreCloseButton.onClick.AddListener(HideEnergyRestoreOverflowConfirm);
                energyRestoreCloseButton.transform.SetAsLastSibling();
            }

            return new HudRefs
            {
                canvas = canvas,
                raycaster = raycaster,
                title = title,
                description = description,
                stats = stats,
                meta = meta,
                selectedInfoButton = tooltipInfoButton,
                statCards = statCards,
                growthBonusRoot = growthBonusRow.rectTransform,
                growthBonusText = growthBonusText,
                seeds = seeds,
                water = water,
                fertilizer = fertilizer,
                feedback = feedback,
                bottomMenuRoot = bottomMenuRoot.rectTransform,
                bottomTabs = bottomTabs,
                bottomScreenRoot = bottomScreenRoot.rectTransform,
                shopScreen = shopScreen,
                shopScroll = shopScroll,
                buildRibbonRoot = buildRibbonRoot.rectTransform,
                buildRibbonResourceRow = buildResourceRow.rectTransform,
                buildRibbonFooter = buildRibbonFooter.rectTransform,
                buildRibbonCloseButton = buildRibbonCloseButton,
                buildOffersScroll = buildOffersScroll,
                buildOfferRefs = buildOfferRefs,
                buildEmptyText = buildEmptyText,
                buildStraw = straw,
                buildWood = wood,
                buildStone = stone,
                buildSteel = steel,
                buildGlass = glass,
                mailScreen = mailScreen,
                mailQueueText = mailQueueText,
                mailEntryButton = mailEntryButton,
                mailEntryIcon = mailEntryIcon,
                mailEntryMeta = mailEntryMeta,
                mailQueueStripPanel = mailQueueStripPanel.rectTransform,
                mailQueueStripContent = mailQueueStripContent,
                mailEmptyText = mailEmptyText,
                questScreen = questScreen,
                questScroll = questScroll,
                questScrollContent = questScrollContent,
                levelUpOverlayRoot = levelUpOverlay.rectTransform,
                levelUpOverlayGroup = levelUpOverlayGroup,
                levelUpCard = levelUpCard.rectTransform,
                levelUpTitle = levelUpTitle,
                levelUpBodyPrimary = levelUpBodyPrimary,
                levelUpBodySecondary = levelUpBodySecondary,
                levelUpFooter = levelUpFooter,
                questInfoOverlay = infoOverlay.rectTransform,
                questInfoTitle = infoTitle,
                questInfoBody = infoBody,
                itemDetailOverlay = itemDetailOverlay.rectTransform,
                itemDetailTitle = itemDetailTitle,
                itemDetailBody = itemDetailBody,
                itemDetailEvolutionRoot = itemDetailEvolutionPanel.rectTransform,
                energyRestoreOverflowOverlay = energyRestoreOverlay.rectTransform,
                energyRestoreOverflowTitle = energyRestoreTitle,
                energyRestoreOverflowBody = energyRestoreBody,
                energyRestoreOverflowFeedButton = energyRestoreFeedButton
            };
        }

        private CurrencyBarRefs CreateCurrencyBar(Transform parent, string name, string iconSpriteResource, string fallbackIconText, Color fillColor, Vector2 anchorMin, Vector2 anchorMax)
        {
            Image frame = CreatePanel(parent, name, HudCurrencyFrameColor, anchorMin, anchorMax);
            ApplyHudBarSprite(frame);
            Image track = CreatePanel(frame.transform, "Track", HudCurrencyTrackColor, new Vector2(0.125f, 0.12f), new Vector2(0.975f, 0.88f));
            ApplyHudBarSprite(track);
            Image fill = CreatePanel(track.transform, "Fill", fillColor, Vector2.zero, Vector2.one);
            ApplyHudBarSprite(fill);
            fill.raycastTarget = false;
            Image flash = CreatePanel(track.transform, "Flash", new Color(1f, 1f, 1f, 0f), Vector2.zero, Vector2.one);
            ApplyHudBarSprite(flash);
            flash.raycastTarget = false;

            RectTransform iconArea = new GameObject("IconArea").AddComponent<RectTransform>();
            iconArea.SetParent(frame.transform, false);
            iconArea.anchorMin = new Vector2(-0.035f, -0.1f);
            iconArea.anchorMax = new Vector2(0.255f, 1.1f);
            iconArea.offsetMin = Vector2.zero;
            iconArea.offsetMax = Vector2.zero;
            if (TryLoadUiSprite(iconSpriteResource, out Sprite iconSprite))
            {
                Image iconImage = CreateSpriteImage(iconArea, "IconSprite", iconSprite, Vector2.zero, Vector2.one);
                iconImage.color = Color.white;
            }
            else
            {
                Text iconLabel = CreateOutlinedUiText(iconArea, "IconLabel", 25, FontStyle.Bold, TextAnchor.MiddleCenter, Vector2.zero, Vector2.one, new Color(1f, 0.97f, 0.86f, 1f), new Color(0.16f, 0.08f, 0.03f, 0.95f), new Vector2(1.5f, -1.5f));
                iconLabel.text = fallbackIconText;
            }

            Text value = CreateOutlinedUiText(frame.transform, "Value", 34, FontStyle.Bold, TextAnchor.MiddleCenter, new Vector2(0.25f, 0.05f), new Vector2(0.95f, 0.95f), Color.white, new Color(0.13f, 0.06f, 0.02f, 0.96f), new Vector2(2.5f, -2.5f));
            value.text = "0";

            return new CurrencyBarRefs
            {
                root = frame.rectTransform,
                track = track.rectTransform,
                fill = fill,
                flash = flash,
                value = value
            };
        }

        private void ApplyHudBarSprite(Image image)
        {
            if (image == null || _hudBarSprite == null)
            {
                return;
            }

            image.sprite = _hudBarSprite;
            image.type = Image.Type.Sliced;
        }

        private HudStatCardRefs CreateHudStatCard(Transform parent, string name, Vector2 anchorMin, Vector2 anchorMax)
        {
            Image root = CreatePanel(parent, name, new Color(0.24f, 0.46f, 0.26f, 0.96f), anchorMin, anchorMax);
            root.gameObject.SetActive(false);
            Text header = CreateOutlinedUiText(root.transform, "Header", 17, FontStyle.Bold, TextAnchor.UpperCenter, new Vector2(0.06f, 0.76f), new Vector2(0.94f, 0.95f), new Color(0.96f, 0.94f, 0.86f, 1f), new Color(0.12f, 0.06f, 0.03f, 0.95f), new Vector2(1.5f, -1.5f));
            Image iconFrame = CreatePanel(root.transform, "IconFrame", new Color(1f, 1f, 1f, 0f), new Vector2(0.16f, 0.35f), new Vector2(0.84f, 0.74f), false);
            iconFrame.raycastTarget = false;
            Image icon = CreateSpriteImage(iconFrame.transform, "Icon", _solidSprite, Vector2.zero, Vector2.one);
            icon.gameObject.SetActive(false);
            Text iconFallback = CreateOutlinedUiText(iconFrame.transform, "IconFallback", 26, FontStyle.Bold, TextAnchor.MiddleCenter, new Vector2(0f, 0f), new Vector2(1f, 1f), new Color(1f, 0.96f, 0.88f, 1f), new Color(0.12f, 0.06f, 0.03f, 0.95f), new Vector2(1.5f, -1.5f));
            iconFallback.gameObject.SetActive(false);
            Text value = CreateOutlinedUiText(root.transform, "Value", 24, FontStyle.Bold, TextAnchor.LowerCenter, new Vector2(0.08f, 0.07f), new Vector2(0.92f, 0.34f), Color.white, new Color(0.12f, 0.06f, 0.03f, 0.95f), new Vector2(2f, -2f));

            return new HudStatCardRefs
            {
                root = root.rectTransform,
                background = root,
                header = header,
                icon = icon,
                iconFallback = iconFallback,
                value = value
            };
        }

        private void ClearHudStatCards()
        {
            if (_hud == null || _hud.statCards == null)
            {
                return;
            }

            for (int i = 0; i < _hud.statCards.Length; i++)
            {
                HudStatCardRefs card = _hud.statCards[i];
                if (card?.root != null)
                {
                    card.root.gameObject.SetActive(false);
                }
            }
        }

        private void SetHudStatCard(HudStatCardRefs card, string header, string iconResource, string fallbackIconText, string value, Color panelColor, Color valueColor, Sprite fallbackSprite = null)
        {
            if (card == null || card.root == null || card.background == null || card.header == null || card.value == null)
            {
                return;
            }

            card.root.gameObject.SetActive(true);
            card.background.color = panelColor;
            card.header.text = header;
            card.value.text = value;
            card.value.color = valueColor;

            Sprite iconSprite = null;
            bool hasSprite = false;
            if (!string.IsNullOrWhiteSpace(iconResource) && TryLoadUiSprite(iconResource, out Sprite loadedSprite))
            {
                iconSprite = loadedSprite;
                hasSprite = true;
            }
            else if (fallbackSprite != null)
            {
                iconSprite = fallbackSprite;
                hasSprite = true;
            }

            if (card.icon != null)
            {
                card.icon.gameObject.SetActive(hasSprite);
                if (hasSprite)
                {
                    card.icon.sprite = iconSprite;
                    card.icon.color = Color.white;
                }
            }

            if (card.iconFallback != null)
            {
                bool showFallback = !hasSprite;
                card.iconFallback.gameObject.SetActive(showFallback);
                if (showFallback)
                {
                    card.iconFallback.text = fallbackIconText;
                }
            }
        }

        private Image CreatePanel(Transform parent, string name, Color color, Vector2 anchorMin, Vector2 anchorMax, bool rounded = true)
        {
            GameObject go = new GameObject(name);
            go.transform.SetParent(parent, false);
            RectTransform rect = go.AddComponent<RectTransform>();
            rect.anchorMin = anchorMin;
            rect.anchorMax = anchorMax;
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;
            Image image = go.AddComponent<Image>();
            if (rounded && _roundedPanelSprite != null)
            {
                image.sprite = _roundedPanelSprite;
                image.type = Image.Type.Sliced;
            }

            image.color = color;
            return image;
        }

        private Image CreateSpriteImage(Transform parent, string name, Sprite sprite, Vector2 anchorMin, Vector2 anchorMax)
        {
            GameObject go = new GameObject(name);
            go.transform.SetParent(parent, false);
            RectTransform rect = go.AddComponent<RectTransform>();
            rect.anchorMin = anchorMin;
            rect.anchorMax = anchorMax;
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;

            Image image = go.AddComponent<Image>();
            image.sprite = sprite;
            image.preserveAspect = true;
            image.color = Color.white;
            image.raycastTarget = false;
            return image;
        }

        private Text CreateText(Transform parent, string name, int size, FontStyle style, TextAnchor anchor, Vector2 anchorMin, Vector2 anchorMax)
        {
            GameObject go = new GameObject(name);
            go.transform.SetParent(parent, false);
            RectTransform rect = go.AddComponent<RectTransform>();
            rect.anchorMin = anchorMin;
            rect.anchorMax = anchorMax;
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;

            Text text = go.AddComponent<Text>();
            text.font = _uiFont;
            text.fontSize = size;
            text.fontStyle = style;
            text.alignment = anchor;
            text.horizontalOverflow = HorizontalWrapMode.Wrap;
            text.verticalOverflow = VerticalWrapMode.Truncate;
            text.color = new Color(0.95f, 0.97f, 1f, 1f);
            text.text = string.Empty;
            text.raycastTarget = false;
            return text;
        }

        private BottomMenuTabRefs CreateBottomMenuTabButton(Transform parent, BottomMenuTab tab, string label, string iconResource, Vector2 anchorMin, Vector2 anchorMax, bool hasButtonBackground = true, bool iconIsHero = false)
        {
            Image buttonImage = CreatePanel(parent, $"{tab}Tab", BottomMenuTabNormalColor, anchorMin, anchorMax);
            Button button = buttonImage.gameObject.AddComponent<Button>();
            button.transition = Selectable.Transition.None;
            buttonImage.color = hasButtonBackground ? BottomMenuTabNormalColor : new Color(1f, 1f, 1f, 0f);

            Image frameGlow = null;
            if (hasButtonBackground)
            {
                frameGlow = CreatePanel(buttonImage.transform, "FrameGlow", new Color(0.96f, 0.78f, 0.28f, 0.16f), new Vector2(0.03f, 0.02f), new Vector2(0.97f, 0.98f));
                frameGlow.raycastTarget = false;
            }

            RectTransform iconArea = new GameObject("IconArea").AddComponent<RectTransform>();
            iconArea.SetParent(buttonImage.transform, false);
            iconArea.anchorMin = iconIsHero ? new Vector2(-0.18f, 0.3f) : new Vector2(-0.04f, 0.38f);
            iconArea.anchorMax = iconIsHero ? new Vector2(1.18f, 1.42f) : new Vector2(1.04f, 1.2f);
            iconArea.offsetMin = Vector2.zero;
            iconArea.offsetMax = Vector2.zero;
            iconArea.SetAsLastSibling();

            Vector2 iconAnchorMin = iconIsHero ? new Vector2(0f, 0f) : new Vector2(0.02f, 0.02f);
            Vector2 iconAnchorMax = iconIsHero ? new Vector2(1f, 1f) : new Vector2(0.98f, 0.98f);
            Image iconImage = null;
            if (TryLoadUiSprite(iconResource, out Sprite iconSprite))
            {
                iconImage = CreateSpriteImage(iconArea.transform, "Icon", iconSprite, iconAnchorMin, iconAnchorMax);
                iconImage.color = Color.white;
            }

            Text labelText = CreateOutlinedUiText(buttonImage.transform, "Label", 28, FontStyle.Bold, TextAnchor.MiddleCenter, new Vector2(0.04f, 0.16f), new Vector2(0.96f, 0.39f), BottomMenuTabLabelColor, new Color(0.16f, 0.07f, 0.04f, 0.96f), new Vector2(2.5f, -2.5f));
            labelText.text = label;

            GameObject spacer = new GameObject("BottomSpacer");
            spacer.transform.SetParent(buttonImage.transform, false);
            RectTransform spacerRect = spacer.AddComponent<RectTransform>();
            spacerRect.anchorMin = new Vector2(0f, 0f);
            spacerRect.anchorMax = new Vector2(1f, 0.2f);
            spacerRect.offsetMin = Vector2.zero;
            spacerRect.offsetMax = Vector2.zero;
            Image spacerTint = spacer.AddComponent<Image>();
            spacerTint.color = BottomMenuSpacerColor;
            spacerTint.raycastTarget = false;

            Image notifierBadge = CreatePanel(buttonImage.transform, "NotifierBadge", new Color(0.9f, 0.18f, 0.16f, 0.98f), new Vector2(0.72f, 0.62f), new Vector2(0.95f, 0.9f));
            Text notifierText = CreateOutlinedUiText(notifierBadge.transform, "NotifierText", 26, FontStyle.Bold, TextAnchor.MiddleCenter, new Vector2(0f, 0f), new Vector2(1f, 1f), new Color(1f, 0.98f, 0.94f, 1f), new Color(0.34f, 0.04f, 0.02f, 0.96f), new Vector2(1.5f, -1.5f));
            notifierText.text = "!";
            notifierBadge.gameObject.SetActive(false);

            Image rewardPreview = CreatePanel(buttonImage.transform, "RewardPreview", new Color(1f, 1f, 1f, 0f), new Vector2(0.34f, 0.6f), new Vector2(0.68f, 0.98f), false);
            rewardPreview.raycastTarget = false;
            FitRectSquareInParent(rewardPreview.rectTransform);

            Image rewardPreviewGlow = CreateSpriteImage(rewardPreview.transform, "Glow", _mergePreviewSprite != null ? _mergePreviewSprite : _solidSprite, new Vector2(-0.14f, -0.14f), new Vector2(1.14f, 1.14f));
            rewardPreviewGlow.color = new Color(1f, 0.94f, 0.34f, 0.58f);
            rewardPreviewGlow.transform.SetAsFirstSibling();

            Image rewardPreviewIcon = CreateSpriteImage(rewardPreview.transform, "Icon", _solidSprite, new Vector2(0.04f, 0.04f), new Vector2(0.96f, 0.96f));
            rewardPreview.gameObject.SetActive(false);

            return new BottomMenuTabRefs
            {
                tab = tab,
                button = button,
                background = buttonImage,
                frameGlow = frameGlow,
                iconImage = iconImage,
                hasBackground = hasButtonBackground,
                label = labelText,
                notifierRoot = notifierBadge.rectTransform,
                notifierText = notifierText,
                rewardPreviewRoot = rewardPreview.rectTransform,
                rewardPreviewGlow = rewardPreviewGlow.rectTransform,
                rewardPreviewIcon = rewardPreviewIcon
            };
        }

        private ScreenRefs CreateBottomScreenShell(Transform parent, string name, string title, out RectTransform contentRoot, out Button closeButton)
        {
            Image root = CreatePanel(parent, name, BottomScreenPanelColor, Vector2.zero, Vector2.one);
            root.gameObject.SetActive(false);
            CreatePanel(root.transform, "Inset", BottomScreenInsetColor, new Vector2(0.015f, 0.015f), new Vector2(0.985f, 0.985f));
            Text titleText = CreateOutlinedUiText(root.transform, "Title", 42, FontStyle.Bold, TextAnchor.MiddleCenter, new Vector2(0.08f, 0.88f), new Vector2(0.92f, 0.98f), new Color(1f, 0.94f, 0.76f, 1f), new Color(0.16f, 0.07f, 0.03f, 0.98f), new Vector2(3f, -3f));
            titleText.text = title;

            Image content = CreatePanel(root.transform, "Content", new Color(0.29f, 0.16f, 0.1f, 0.95f), new Vector2(0.02f, 0.14f), new Vector2(0.98f, 0.86f));
            Image footer = CreatePanel(root.transform, "Footer", new Color(0.3f, 0.14f, 0.1f, 0.98f), new Vector2(0.02f, 0.02f), new Vector2(0.98f, 0.12f));
            closeButton = CreateFooterCloseButton(footer.transform, "CloseButton", new Vector2(0.01f, 0.08f), new Vector2(0.18f, 0.92f));
            CreatePanel(footer.transform, "FutureTabsReserve", new Color(0.24f, 0.1f, 0.08f, 0.85f), new Vector2(0.24f, 0.08f), new Vector2(0.99f, 0.92f));
            contentRoot = content.rectTransform;

            return new ScreenRefs
            {
                root = root.rectTransform,
                closeButton = closeButton,
                title = titleText,
                content = content.rectTransform
            };
        }

        private ScrollRect CreateVerticalScrollArea(Transform parent, string name, out RectTransform content)
        {
            GameObject root = new GameObject(name);
            root.transform.SetParent(parent, false);
            RectTransform rootRect = root.AddComponent<RectTransform>();
            rootRect.anchorMin = Vector2.zero;
            rootRect.anchorMax = Vector2.one;
            rootRect.offsetMin = Vector2.zero;
            rootRect.offsetMax = Vector2.zero;

            ScrollRect scroll = root.AddComponent<ScrollRect>();
            scroll.horizontal = false;
            scroll.vertical = true;
            scroll.inertia = true;
            scroll.decelerationRate = 0.135f;
            scroll.scrollSensitivity = 36f;

            Image viewport = CreatePanel(root.transform, "Viewport", new Color(1f, 1f, 1f, 0.015f), Vector2.zero, Vector2.one, false);
            Mask mask = viewport.gameObject.AddComponent<Mask>();
            mask.showMaskGraphic = false;

            GameObject contentObject = new GameObject("Content");
            contentObject.transform.SetParent(viewport.transform, false);
            content = contentObject.AddComponent<RectTransform>();
            content.anchorMin = new Vector2(0f, 1f);
            content.anchorMax = new Vector2(1f, 1f);
            content.pivot = new Vector2(0.5f, 1f);
            content.offsetMin = new Vector2(8f, 0f);
            content.offsetMax = new Vector2(-8f, 0f);

            scroll.viewport = viewport.rectTransform;
            scroll.content = content;
            return scroll;
        }

        private ScrollRect CreateHorizontalScrollArea(Transform parent, string name, out RectTransform content)
        {
            GameObject root = new GameObject(name);
            root.transform.SetParent(parent, false);
            RectTransform rootRect = root.AddComponent<RectTransform>();
            rootRect.anchorMin = Vector2.zero;
            rootRect.anchorMax = Vector2.one;
            rootRect.offsetMin = Vector2.zero;
            rootRect.offsetMax = Vector2.zero;

            ScrollRect scroll = root.AddComponent<ScrollRect>();
            scroll.horizontal = true;
            scroll.vertical = false;
            scroll.inertia = true;
            scroll.decelerationRate = 0.135f;
            scroll.scrollSensitivity = 36f;

            Image viewport = CreatePanel(root.transform, "Viewport", new Color(1f, 1f, 1f, 0.015f), Vector2.zero, Vector2.one, false);
            Mask mask = viewport.gameObject.AddComponent<Mask>();
            mask.showMaskGraphic = false;

            GameObject contentObject = new GameObject("Content");
            contentObject.transform.SetParent(viewport.transform, false);
            content = contentObject.AddComponent<RectTransform>();
            content.anchorMin = new Vector2(0f, 0.5f);
            content.anchorMax = new Vector2(0f, 0.5f);
            content.pivot = new Vector2(0f, 0.5f);
            content.offsetMin = new Vector2(0f, 0f);
            content.offsetMax = new Vector2(0f, 0f);

            scroll.viewport = viewport.rectTransform;
            scroll.content = content;
            return scroll;
        }

        private Button CreateOfferCard(Transform parent, string name, string title, string description, string meta, out Image iconImage, out Text metaText)
        {
            Image card = CreatePanel(parent, name, BottomScreenCardColor, new Vector2(0.12f, 0.2f), new Vector2(0.88f, 0.74f));
            Button button = card.gameObject.AddComponent<Button>();
            button.transition = Selectable.Transition.None;
            CreatePanel(card.transform, "AccentBar", BottomScreenAccentColor, new Vector2(0.04f, 0.84f), new Vector2(0.96f, 0.91f));
            Image iconFrame = CreatePanel(card.transform, "IconFrame", new Color(0.96f, 0.88f, 0.64f, 0.16f), new Vector2(0.33f, 0.36f), new Vector2(0.67f, 0.78f));
            FitRectSquareInParent(iconFrame.rectTransform);
            iconImage = CreateSpriteImage(iconFrame.transform, "Icon", _solidSprite, new Vector2(0.08f, 0.08f), new Vector2(0.92f, 0.92f));
            Text titleText = CreateOutlinedUiText(card.transform, "Title", 34, FontStyle.Bold, TextAnchor.MiddleCenter, new Vector2(0.08f, 0.72f), new Vector2(0.92f, 0.9f), BottomMenuTabLabelColor, new Color(0.12f, 0.06f, 0.03f, 0.92f), new Vector2(2f, -2f));
            titleText.text = title;
            Text descriptionText = CreateOutlinedUiText(card.transform, "Description", 24, FontStyle.Normal, TextAnchor.MiddleCenter, new Vector2(0.08f, 0.2f), new Vector2(0.92f, 0.34f), new Color(0.96f, 0.92f, 0.84f, 0.96f), new Color(0.12f, 0.06f, 0.03f, 0.88f), new Vector2(1.5f, -1.5f));
            descriptionText.text = description;
            metaText = CreateOutlinedUiText(card.transform, "Meta", 28, FontStyle.Bold, TextAnchor.MiddleCenter, new Vector2(0.08f, 0.06f), new Vector2(0.92f, 0.18f), new Color(1f, 0.94f, 0.66f, 1f), new Color(0.12f, 0.06f, 0.03f, 0.95f), new Vector2(2f, -2f));
            metaText.text = meta;
            return button;
        }

        private BuildOfferRefs CreateBuildRibbonOfferCard(Transform parent, BuildOffer offer)
        {
            Image card = CreatePanel(parent, $"BuildOffer_{offer.itemId}", BottomScreenCardColor, Vector2.zero, Vector2.one);
            RectTransform cardRect = card.rectTransform;
            cardRect.sizeDelta = new Vector2(286f, 228f);
            LayoutElement layout = card.gameObject.AddComponent<LayoutElement>();
            layout.minWidth = 286f;
            layout.preferredWidth = 286f;
            layout.minHeight = 228f;
            layout.preferredHeight = 228f;

            Button purchaseButton = card.gameObject.AddComponent<Button>();
            purchaseButton.transition = Selectable.Transition.None;

            Image icon = CreateSpriteImage(card.transform, "Icon", _solidSprite, new Vector2(0.04f, 0.2f), new Vector2(0.62f, 0.9f));

            Button infoButton = CreateMiniIconButton(card.transform, "InfoButton", "i", new Vector2(0.82f, 0.62f), new Vector2(0.95f, 0.88f));
            Text titleText = CreateOutlinedUiText(card.transform, "Title", 24, FontStyle.Bold, TextAnchor.MiddleLeft, new Vector2(0.62f, 0.42f), new Vector2(0.94f, 0.72f), BottomMenuTabLabelColor, new Color(0.12f, 0.06f, 0.03f, 0.92f), new Vector2(2f, -2f));
            Text priceValueText = CreateOutlinedUiText(card.transform, "PriceValue", 28, FontStyle.Bold, TextAnchor.MiddleRight, new Vector2(0.18f, 0.08f), new Vector2(0.48f, 0.24f), new Color(1f, 0.94f, 0.66f, 1f), new Color(0.12f, 0.06f, 0.03f, 0.95f), new Vector2(2f, -2f));
            Image priceIcon = CreateSpriteImage(card.transform, "PriceIcon", _solidSprite, new Vector2(0.5f, 0.085f), new Vector2(0.66f, 0.235f));

            titleText.text = _definitions.TryGetValue(offer.itemId, out ItemDefinition definition) ? definition.name : offer.itemId;
            priceValueText.text = offer.costAmount.ToString(CultureInfo.InvariantCulture);
            if (TryLoadUiSprite(GetResourceUiSpriteResource(offer.costResource), out Sprite priceSprite))
            {
                priceIcon.sprite = priceSprite;
                priceIcon.color = Color.white;
            }
            else
            {
                priceIcon.color = new Color(0.78f, 0.62f, 0.38f, 1f);
            }

            if (definition != null && TryLoadItemSprite(definition, out Sprite itemSprite))
            {
                icon.sprite = itemSprite;
                icon.color = Color.white;
            }
            else if (definition != null)
            {
                icon.color = definition.color;
            }
            else
            {
                icon.color = new Color(0.78f, 0.62f, 0.38f, 1f);
            }

            return new BuildOfferRefs
            {
                offer = offer,
                card = card.rectTransform,
                background = card,
                purchaseButton = purchaseButton,
                infoButton = infoButton,
                icon = icon,
                titleText = titleText,
                priceValueText = priceValueText,
                priceIcon = priceIcon
            };
        }

        private void CreateGemPackCard(Transform parent, ShopGemPack pack)
        {
            Image card = CreatePanel(parent, $"GemPack_{pack.gems}", BottomScreenCardColor, Vector2.zero, Vector2.one);
            Button button = card.gameObject.AddComponent<Button>();
            button.transition = Selectable.Transition.None;
            RectTransform cardRect = card.rectTransform;
            cardRect.sizeDelta = new Vector2(250f, 280f);

            Image iconPanel = CreatePanel(card.transform, "GemIconPanel", new Color(0.36f, 0.82f, 1f, 0.18f), new Vector2(0.12f, 0.52f), new Vector2(0.88f, 0.88f));
            Text gemIcon = CreateOutlinedUiText(iconPanel.transform, "GemIcon", 44, FontStyle.Bold, TextAnchor.MiddleCenter, new Vector2(0f, 0f), new Vector2(1f, 1f), new Color(0.72f, 0.98f, 1f, 1f), new Color(0.0f, 0.16f, 0.24f, 0.9f), new Vector2(2f, -2f));
            gemIcon.text = "G";

            Text amountText = CreateOutlinedUiText(card.transform, "Amount", 32, FontStyle.Bold, TextAnchor.MiddleCenter, new Vector2(0.08f, 0.26f), new Vector2(0.92f, 0.46f), BottomMenuTabLabelColor, new Color(0.12f, 0.06f, 0.03f, 0.95f), new Vector2(2f, -2f));
            amountText.text = $"{pack.gems} Gems";
            Text priceText = CreateOutlinedUiText(card.transform, "Price", 34, FontStyle.Bold, TextAnchor.MiddleCenter, new Vector2(0.08f, 0.08f), new Vector2(0.92f, 0.24f), new Color(1f, 0.95f, 0.66f, 1f), new Color(0.12f, 0.06f, 0.03f, 0.98f), new Vector2(2.5f, -2.5f));
            priceText.text = pack.priceLabel;

            RectTransform cardTransform = card.rectTransform;
            button.onClick.AddListener(() =>
            {
                ShowUiFeedback(GetRectScreenCenter(cardTransform), "Gem purchases will arrive in future updates", new Color(0.74f, 0.98f, 1f, 1f));
            });
        }

        private Button CreateMiniIconButton(Transform parent, string name, string label, Vector2 anchorMin, Vector2 anchorMax)
        {
            Image buttonImage = CreatePanel(parent, name, new Color(0.7f, 0.36f, 0.18f, 0.98f), anchorMin, anchorMax);
            Button button = buttonImage.gameObject.AddComponent<Button>();
            button.transition = Selectable.Transition.None;
            Text iconText = CreateOutlinedUiText(buttonImage.transform, "Label", 26, FontStyle.Bold, TextAnchor.MiddleCenter, new Vector2(0f, 0f), new Vector2(1f, 1f), new Color(1f, 0.96f, 0.88f, 1f), new Color(0.22f, 0.08f, 0.04f, 0.95f), new Vector2(2f, -2f));
            iconText.text = label;
            return button;
        }

        private Text CreateBuildResourceChip(Transform parent, string name, string iconResource, Vector2 anchorMin, Vector2 anchorMax)
        {
            Image chip = CreatePanel(parent, name, new Color(0.22f, 0.14f, 0.09f, 0.95f), anchorMin, anchorMax);
            if (TryLoadUiSprite(iconResource, out Sprite currencySprite))
            {
                CreateSpriteImage(chip.transform, "Icon", currencySprite, new Vector2(0.08f, 0.12f), new Vector2(0.36f, 0.88f));
            }

            Text valueText = CreateOutlinedUiText(chip.transform, "Value", 28, FontStyle.Bold, TextAnchor.MiddleLeft, new Vector2(0.42f, 0.08f), new Vector2(0.94f, 0.92f), Color.white, new Color(0.08f, 0.04f, 0.02f, 0.95f), new Vector2(2f, -2f));
            valueText.text = "0";
            return valueText;
        }

        private Button CreateFooterCloseButton(Transform parent, string name, Vector2 anchorMin, Vector2 anchorMax)
        {
            Image buttonImage = CreatePanel(parent, name, new Color(0.7f, 0.23f, 0.22f, 0.98f), anchorMin, anchorMax);
            Button button = buttonImage.gameObject.AddComponent<Button>();
            button.transition = Selectable.Transition.None;
            Text label = CreateOutlinedUiText(buttonImage.transform, "Label", 48, FontStyle.Bold, TextAnchor.MiddleCenter, new Vector2(0f, 0f), new Vector2(1f, 1f), new Color(1f, 0.95f, 0.9f, 1f), new Color(0.22f, 0.06f, 0.05f, 0.96f), new Vector2(2.5f, -2.5f));
            label.text = "X";
            return button;
        }

        private Text CreateOutlinedUiText(Transform parent, string name, int size, FontStyle style, TextAnchor anchor, Vector2 anchorMin, Vector2 anchorMax, Color textColor, Color outlineColor, Vector2 outlineDistance)
        {
            Text text = CreateText(parent, name, size, style, anchor, anchorMin, anchorMax);
            text.color = textColor;
            ApplyUiOutline(text, outlineColor, outlineDistance);
            return text;
        }

        private void ApplyUiOutline(Graphic graphic, Color outlineColor, Vector2 outlineDistance)
        {
            if (graphic == null)
            {
                return;
            }

            Outline outline = graphic.gameObject.AddComponent<Outline>();
            outline.effectColor = outlineColor;
            outline.effectDistance = outlineDistance;
        }

        private static Sprite BuildSolidSprite()
        {
            Texture2D texture = new Texture2D(1, 1, TextureFormat.RGBA32, false);
            texture.filterMode = FilterMode.Point;
            texture.wrapMode = TextureWrapMode.Clamp;
            texture.SetPixel(0, 0, Color.white);
            texture.Apply();
            return Sprite.Create(texture, new Rect(0, 0, 1, 1), new Vector2(0.5f, 0.5f), 1f);
        }

        private static Sprite BuildFrameSprite(int size, int border)
        {
            Texture2D texture = new Texture2D(size, size, TextureFormat.RGBA32, false);
            texture.filterMode = FilterMode.Point;
            texture.wrapMode = TextureWrapMode.Clamp;

            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    bool isBorder = x < border || x >= size - border || y < border || y >= size - border;
                    texture.SetPixel(x, y, isBorder ? Color.white : new Color(1f, 1f, 1f, 0f));
                }
            }

            texture.Apply();
            return Sprite.Create(texture, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), size);
        }

        private static Sprite BuildMergePreviewSprite(int size, float innerRadius01, float outerRadius01)
        {
            Texture2D texture = new Texture2D(size, size, TextureFormat.RGBA32, false);
            texture.filterMode = FilterMode.Bilinear;
            texture.wrapMode = TextureWrapMode.Clamp;

            Vector2 center = new Vector2((size - 1) * 0.5f, (size - 1) * 0.5f);
            float maxRadius = size * 0.5f;
            float innerRadius = maxRadius * Mathf.Clamp01(innerRadius01);
            float outerRadius = maxRadius * Mathf.Clamp01(outerRadius01);
            float glowRadius = outerRadius * 0.72f;

            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    float distance = Vector2.Distance(new Vector2(x, y), center);
                    float ring = 1f - Mathf.Clamp01(Mathf.Abs(distance - ((innerRadius + outerRadius) * 0.5f)) / Mathf.Max(1f, (outerRadius - innerRadius) * 0.5f));
                    ring = Mathf.Pow(ring, 1.8f) * 0.9f;

                    float glow = 1f - Mathf.Clamp01(distance / Mathf.Max(1f, glowRadius));
                    glow = Mathf.Pow(glow, 2.6f) * 0.22f;

                    float alpha = Mathf.Clamp01(ring + glow);
                    texture.SetPixel(x, y, new Color(1f, 1f, 1f, alpha));
                }
            }

            texture.Apply();
            return Sprite.Create(texture, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), size);
        }

        private static Sprite BuildSoftEllipseSprite(int width, int height)
        {
            Texture2D texture = new Texture2D(width, height, TextureFormat.RGBA32, false);
            texture.filterMode = FilterMode.Bilinear;
            texture.wrapMode = TextureWrapMode.Clamp;

            Vector2 center = new Vector2((width - 1) * 0.5f, (height - 1) * 0.5f);
            float radiusX = Mathf.Max(1f, width * 0.5f);
            float radiusY = Mathf.Max(1f, height * 0.5f);
            for (int y = 0; y < height; y++)
            {
                for (int x = 0; x < width; x++)
                {
                    float nx = (x - center.x) / radiusX;
                    float ny = (y - center.y) / radiusY;
                    float distance = Mathf.Sqrt((nx * nx) + (ny * ny));
                    float alpha = 1f - Mathf.Clamp01(distance);
                    alpha = Mathf.Pow(alpha, 2.15f);
                    texture.SetPixel(x, y, new Color(1f, 1f, 1f, alpha));
                }
            }

            texture.Apply();
            return Sprite.Create(texture, new Rect(0, 0, width, height), new Vector2(0.5f, 0.5f), Mathf.Max(width, height));
        }

        private static Sprite BuildLeftRoundedBarSprite(int size, int radius)
        {
            Texture2D texture = new Texture2D(size, size, TextureFormat.RGBA32, false);
            texture.filterMode = FilterMode.Bilinear;
            texture.wrapMode = TextureWrapMode.Clamp;

            float cy = (size - 1) * 0.5f;
            float centerX = radius - 0.5f;
            float rectStartX = Mathf.Max(radius - 1, 0);

            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    bool insideRect = x >= rectStartX && y >= 0 && y < size;
                    float dx = x - centerX;
                    float dy = y - cy;
                    bool insideCap = (dx * dx) + (dy * dy) <= (radius * radius);
                    float alpha = (insideRect || insideCap) ? 1f : 0f;
                    texture.SetPixel(x, y, new Color(1f, 1f, 1f, alpha));
                }
            }

            texture.Apply();
            return Sprite.Create(
                texture,
                new Rect(0, 0, size, size),
                new Vector2(0f, 0.5f),
                size,
                0,
                SpriteMeshType.FullRect,
                new Vector4(radius, 0f, radius, radius));
        }

        private static Sprite BuildRoundedPanelSprite(int size, int radius, int border)
        {
            Texture2D texture = new Texture2D(size, size, TextureFormat.RGBA32, false);
            texture.filterMode = FilterMode.Bilinear;
            texture.wrapMode = TextureWrapMode.Clamp;

            float centerMin = radius - 0.5f;
            float centerMax = size - radius - 0.5f;
            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    float dx = 0f;
                    if (x < centerMin)
                    {
                        dx = centerMin - x;
                    }
                    else if (x > centerMax)
                    {
                        dx = x - centerMax;
                    }

                    float dy = 0f;
                    if (y < centerMin)
                    {
                        dy = centerMin - y;
                    }
                    else if (y > centerMax)
                    {
                        dy = y - centerMax;
                    }

                    float distance = Mathf.Sqrt((dx * dx) + (dy * dy));
                    float alpha = distance <= radius ? 1f : 0f;
                    texture.SetPixel(x, y, new Color(1f, 1f, 1f, alpha));
                }
            }

            texture.Apply();
            return Sprite.Create(
                texture,
                new Rect(0, 0, size, size),
                new Vector2(0.5f, 0.5f),
                size,
                0,
                SpriteMeshType.FullRect,
                new Vector4(border, border, border, border));
        }

        [Serializable]
        private sealed class SaveData
        {
            public int version;
            public int columns;
            public int rows;
            public int seeds;
            public int water;
            public int fertilizer;
            public int straw;
            public int wood;
            public int stone;
            public int metal;
            public int plastic;
            public int steel;
            public int glass;
            public int dragonLevel;
            public int dragonXp;
            public float seedTickTimer;
            public long lastSavedUnixSeconds;
            public int selectedX;
            public int selectedY;
            public int questGeneratedChiliSeedCount;
            public int questMergeCount;
            public int questAnnaTapCount;
            public int questFeedSeedCount;
            public int questFeedHayCount;
            public int questChestOpenCount;
            public int questCrowDefeatCount;
            public int questBuiltBarnCount;
            public int questBuiltSaplingStandCount;
            public int questHighestHayLevel;
            public int questHighestChiliLevel;
            public int questHighestWatermelonLevel;
            public int questHighestSeedTableLevel;
            public int questHighestBarnLevel;
            public int questHighestSaplingStandLevel;
            public int questHighestSaplingFriendLevel;
            public int questHighestRoosterLevel;
            public List<string> claimedQuestTaskKeys;
            public List<int> claimedQuestTiers;
            public List<string> unlockedBuildOfferIds;
            public List<ItemSaveData> items;
            public List<MailEntrySaveData> mailEntries;
        }

        [Serializable]
        private sealed class ItemSaveData
        {
            public string id;
            public int x;
            public int y;
        }

        [Serializable]
        private sealed class MailEntrySaveData
        {
            public string itemId;
            public long receivedAtUnixSeconds;
        }

        private sealed class HudRefs
        {
            public Canvas canvas;
            public GraphicRaycaster raycaster;
            public Text title;
            public Text description;
            public Text stats;
            public Text meta;
            public Button selectedInfoButton;
            public HudStatCardRefs[] statCards;
            public RectTransform growthBonusRoot;
            public Text growthBonusText;
            public CurrencyBarRefs seeds;
            public CurrencyBarRefs water;
            public CurrencyBarRefs fertilizer;
            public Text feedback;
            public RectTransform bottomMenuRoot;
            public BottomMenuTabRefs[] bottomTabs;
            public RectTransform bottomScreenRoot;
            public ScreenRefs shopScreen;
            public ScrollRect shopScroll;
            public RectTransform buildRibbonRoot;
            public RectTransform buildRibbonResourceRow;
            public RectTransform buildRibbonFooter;
            public Button buildRibbonCloseButton;
            public ScrollRect buildOffersScroll;
            public BuildOfferRefs[] buildOfferRefs;
            public Text buildEmptyText;
            public Text buildStraw;
            public Text buildWood;
            public Text buildStone;
            public Text buildSteel;
            public Text buildGlass;
            public ScreenRefs mailScreen;
            public Text mailQueueText;
            public Button mailEntryButton;
            public Image mailEntryIcon;
            public Text mailEntryMeta;
            public RectTransform mailQueueStripPanel;
            public RectTransform mailQueueStripContent;
            public Text mailEmptyText;
            public ScreenRefs questScreen;
            public ScrollRect questScroll;
            public RectTransform questScrollContent;
            public RectTransform questInfoOverlay;
            public Text questInfoTitle;
            public Text questInfoBody;
            public RectTransform itemDetailOverlay;
            public Text itemDetailTitle;
            public Text itemDetailBody;
            public RectTransform itemDetailEvolutionRoot;
            public RectTransform energyRestoreOverflowOverlay;
            public Text energyRestoreOverflowTitle;
            public Text energyRestoreOverflowBody;
            public Button energyRestoreOverflowFeedButton;
            public RectTransform levelUpOverlayRoot;
            public CanvasGroup levelUpOverlayGroup;
            public RectTransform levelUpCard;
            public Text levelUpTitle;
            public Text levelUpBodyPrimary;
            public Text levelUpBodySecondary;
            public Text levelUpFooter;
        }

        private sealed class BoardCellView
        {
            public Vector2Int cell;
            public Transform root;
            public SpriteRenderer fill;
            public SpriteRenderer border;
            public Color fillColor;
            public Color borderColor;
        }

        private sealed class HudStatCardRefs
        {
            public RectTransform root;
            public Image background;
            public Text header;
            public Image icon;
            public Text iconFallback;
            public Text value;
        }

        private sealed class CurrencyBarRefs
        {
            public RectTransform root;
            public RectTransform track;
            public Image fill;
            public Image flash;
            public Text value;
        }

        private sealed class DragonLevelUpResult
        {
            public int previousLevel;
            public int currentLevel;
            public Vector2Int previousBoardSize;
            public Vector2Int targetBoardSize;
            public bool leveledUp;
            public bool boardExpanded;
        }

        private sealed class BottomMenuTabRefs
        {
            public BottomMenuTab tab;
            public Button button;
            public Image background;
            public Image frameGlow;
            public Image iconImage;
            public bool hasBackground;
            public Text label;
            public RectTransform notifierRoot;
            public Text notifierText;
            public RectTransform rewardPreviewRoot;
            public RectTransform rewardPreviewGlow;
            public Image rewardPreviewIcon;
        }

        private sealed class ScreenRefs
        {
            public RectTransform root;
            public RectTransform content;
            public Text title;
            public Button closeButton;
        }

        private sealed class MailEntry
        {
            public string itemId;
            public long receivedAtUnixSeconds;
        }

        private sealed class BuildOffer
        {
            public string itemId;
            public ResourceKind costResource;
            public int costAmount;
        }

        private sealed class BuildOfferRefs
        {
            public BuildOffer offer;
            public RectTransform card;
            public Image background;
            public Button purchaseButton;
            public Button infoButton;
            public Image icon;
            public Text titleText;
            public Text priceValueText;
            public Image priceIcon;
        }

        private sealed class ShopGemPack
        {
            public int gems;
            public string priceLabel;
        }

        private struct CameraPose
        {
            public Vector3 position;
            public float orthographicSize;
        }

        private enum BoardViewMode
        {
            Default = 0,
            BuildRibbon = 1
        }

        private sealed class ItemDefinition
        {
            public string id;
            public string name;
            public string description;
            public ItemType type;
            public int level;
            public ResourceKind spawnCostResource;
            public int spawnCost;
            public string spawnItemId;
            public string[] spawnPoolIds;
            public int[] spawnPoolWeights;
            public Color color;
            public string shortLabel;
            public string spriteResource;
            public float visualScale;
            public float visualHeightScale;
            public bool alignToCellBottom;
            public float visualBottomInsetCells;
            public float idleMotionScale;
            public IdleAnimationStyle idleAnimationStyle;
            public int seedIncome;
            public int waterIncome;
            public int satiety;
            public int damage;
            public bool isLiving;
            public string dragonRejectMessage;
            public ResourceKind cashOutResource;
            public int cashOutAmount;
            public ResourceKind restoreResource;
            public int restorePercentBps;
            public string evolutionLineId;
        }

        private sealed class ItemInstance
        {
            public ItemDefinition definition;
            public Vector2Int cell;
            public Transform transform;
            public Transform visualPivot;
            public Transform visualRoot;
            public SpriteRenderer sprite;
            public SpriteRenderer shadow;
            public SpriteRenderer frame;
            public SpriteRenderer mergeHint;
            public MeshRenderer label;
            public Vector3 baseScale;
            public Vector3 visualBaseLocalScale;
            public Vector3 visualPivotBaseLocalPosition;
            public Quaternion visualPivotBaseLocalRotation;
            public Vector3 visualBaseLocalPosition;
            public Vector3 mergeHintBaseLocalScale;
            public Vector3 mergeHintBaseLocalPosition;
            public float idleMotionOffset;
        }

        private enum IdleAnimationStyle
        {
            SquashBounce = 0,
            BobTilt = 1
        }

        private enum ItemType
        {
            Generator = 0,
            Crop = 1,
            Support = 2
        }

        private enum BottomMenuTab
        {
            None = 0,
            Shop = 1,
            Build = 2,
            Mail = 3,
            Quest = 4,
            Tech = 5
        }

        private enum ResourceKind
        {
            Seeds = 0,
            Water = 1,
            Fertilizer = 2,
            Straw = 3,
            Wood = 4,
            Stone = 5,
            Steel = 6,
            Glass = 7
        }

        private enum QuestObjectiveType
        {
            GeneratedItemCount = 0,
            ReachItemLevel = 1,
            MergeCount = 2,
            AnnaTapCount = 3,
            FeedItemCount = 4,
            ReachDragonLevel = 5,
            BuildCount = 6,
            OpenChestCount = 7,
            DefeatCrowCount = 8
        }

        private sealed class QuestTierDefinition
        {
            public int tier;
            public string title;
            public string unlockRewardItemId;
            public QuestTaskDefinition[] tasks;
        }

        private sealed class QuestTaskDefinition
        {
            public int index;
            public string title;
            public QuestObjectiveType objectiveType;
            public string targetId;
            public int targetCount;
            public string rewardItemId;
            public string note;
        }
    }
}

