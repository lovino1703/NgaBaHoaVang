using UnityEngine;
using UnityEngine.Rendering.Universal;
using UnityEngine.UI;
using NgaBaHoaVang.Core;
using NgaBaHoaVang.Data;

namespace NgaBaHoaVang.VFX
{
    /// <summary>
    /// Tạo hiệu ứng ánh sáng đèn dầu URP 2D rung nhẹ tự nhiên theo thời gian thực trên quầy hàng.
    /// Kết hợp Perlin Noise + sóng sin đa tần số, tự đồng bộ cường độ theo NightConfigSO (5 đêm)
    /// và hỗ trợ rung đồng bộ một lớp UI Glow nhẹ khi Canvas dùng ScreenSpaceOverlay.
    /// </summary>
    [DisallowMultipleComponent]
    public class OilLampFlicker2D : MonoBehaviour
    {
        [Header("Ánh sáng đèn dầu URP 2D (Point Light)")]
        [SerializeField] private Light2D oilLampLight;

        [Tooltip("Tùy chọn: Global Light 2D của gian tiệm để tự đổi sắc môi trường theo từng đêm (NightConfigSO).")]
        [SerializeField] private Light2D ambientGlobalLight;

        [Header("Cường độ & Màu sắc chuẩn bảng màu GDD")]
        [Min(0f)]
        [SerializeField] private float baseIntensity = 1.25f;

        [Tooltip("Biên độ rung cường độ theo tỉ lệ (±0.08 = ±8% đúng ArtStyle_Guide).")]
        [Range(0f, 0.35f)]
        [SerializeField] private float intensityVariation = 0.08f;

        [Tooltip("Tốc độ rung chủ đạo của bấc đèn dầu.")]
        [Range(0.5f, 12f)]
        [SerializeField] private float flickerSpeed = 4.2f;

        [Tooltip("Biên độ dao động nhẹ bán kính vùng sáng (Point Light Outer Radius).")]
        [Range(0f, 0.2f)]
        [SerializeField] private float radiusVariation = 0.04f;

        [Tooltip("Sắc vàng ấm chính của đèn dầu (#E8C56E - WarmGold).")]
        [SerializeField] private Color warmLampColor = new Color(0.910f, 0.773f, 0.431f, 1f);

        [Tooltip("Sắc cam hổ phách sẫm khi bấc đèn chao gió (#D99B38).")]
        [SerializeField] private Color deepEmberColor = new Color(0.851f, 0.608f, 0.220f, 1f);

        [Range(0f, 1f)]
        [SerializeField] private float colorShiftStrength = 0.35f;

        [Header("Đồng bộ ánh sáng 5 Đêm (NightConfigSO)")]
        [SerializeField] private bool syncWithNightConfig = true;

        [Tooltip("Tốc độ chuyển mượt ánh sáng khi sang đêm mới.")]
        [Range(0.5f, 8f)]
        [SerializeField] private float nightTransitionSpeed = 2.5f;

        [Tooltip("Hệ số tăng độ chập chờn khi mưa bão lớn (ví dụ Đêm 4 rainIntensity cao).")]
        [Range(0f, 1f)]
        [SerializeField] private float stormFlickerBoost = 0.55f;

        [Header("Tùy chọn: Quầng sáng UI đồng bộ (cho Canvas ScreenSpaceOverlay)")]
        [Tooltip("Gắn một UI Image quầng sáng tròn mềm (Raycast Target = OFF) ở góc đèn dầu để nhìn thấy rõ trên Canvas Overlay.")]
        [SerializeField] private Graphic uiLampGlowGraphic;

        [Range(0f, 0.6f)]
        [SerializeField] private float uiGlowBaseAlpha = 0.22f;

        [Range(0f, 0.15f)]
        [SerializeField] private float uiGlowScalePulse = 0.035f;

        [Header("Tùy chọn thời gian")]
        [SerializeField] private bool useUnscaledTime = false;

        private float _noiseSeed;
        private float _baseOuterRadius = 6f;
        private float _targetBaseIntensity;
        private float _currentBaseIntensity;
        private float _currentRainAgitation;
        private float _targetRainAgitation;

        private Color _targetAmbientColor;
        private float _targetAmbientIntensity;
        private bool _hasAmbientTarget;

        private float _flareTimer;
        private float _flareDuration;
        private float _flareBoostMultiplier = 1f;
        private Vector3 _uiGlowInitialScale = Vector3.one;

        private void Reset()
        {
            oilLampLight = GetComponent<Light2D>();
            if (oilLampLight != null)
            {
                baseIntensity = oilLampLight.intensity;
                _baseOuterRadius = oilLampLight.pointLightOuterRadius;
            }
        }

        private void Awake()
        {
            if (oilLampLight == null)
            {
                oilLampLight = GetComponent<Light2D>();
            }

            if (oilLampLight != null)
            {
                if (baseIntensity <= 0.001f)
                {
                    baseIntensity = oilLampLight.intensity;
                }
                _baseOuterRadius = Mathf.Max(0.1f, oilLampLight.pointLightOuterRadius);
            }

            if (uiLampGlowGraphic != null)
            {
                _uiGlowInitialScale = uiLampGlowGraphic.rectTransform.localScale;
                uiLampGlowGraphic.raycastTarget = false;
            }

            _noiseSeed = Random.Range(10f, 999f);
            _currentBaseIntensity = baseIntensity;
            _targetBaseIntensity = baseIntensity;
        }

        private void OnEnable()
        {
            if (syncWithNightConfig)
            {
                GameEvents.OnNightStarted += HandleNightStarted;
            }
        }

        private void OnDisable()
        {
            GameEvents.OnNightStarted -= HandleNightStarted;
        }

        private void Start()
        {
            if (syncWithNightConfig && GameManager.Instance != null)
            {
                ApplyNightConfig(GameManager.Instance.CurrentNight, instant: true);
            }
        }

        private void Update()
        {
            float dt = useUnscaledTime ? Time.unscaledDeltaTime : Time.deltaTime;
            float t = useUnscaledTime ? Time.unscaledTime : Time.time;

            // Chuyển mượt cường độ nền & độ chao gió theo đêm hiện tại
            float lerpStep = 1f - Mathf.Exp(-nightTransitionSpeed * dt);
            _currentBaseIntensity = Mathf.Lerp(_currentBaseIntensity, _targetBaseIntensity, lerpStep);
            _currentRainAgitation = Mathf.Lerp(_currentRainAgitation, _targetRainAgitation, lerpStep);

            if (ambientGlobalLight != null && _hasAmbientTarget)
            {
                ambientGlobalLight.color = Color.Lerp(ambientGlobalLight.color, _targetAmbientColor, lerpStep);
                ambientGlobalLight.intensity = Mathf.Lerp(ambientGlobalLight.intensity, _targetAmbientIntensity, lerpStep);
            }

            // Tính sóng rung tự nhiên: Perlin mượt + 2 tần số sin nhỏ + nhịp gió thoảng
            float effectiveSpeed = flickerSpeed * (1f + _currentRainAgitation * 0.35f);
            float perlin = Mathf.PerlinNoise(_noiseSeed, t * effectiveSpeed) * 2f - 1f;
            float fineWave = Mathf.Sin(t * (effectiveSpeed * 2.35f) + _noiseSeed) * 0.35f
                           + Mathf.Sin(t * (effectiveSpeed * 5.10f) + _noiseSeed * 1.7f) * 0.15f;
            float combinedWave = Mathf.Clamp(perlin * 0.72f + fineWave * 0.28f, -1f, 1f);

            // Hiệu ứng gió lùa làm ngọn bấc hơi chùng nhẹ theo chu kỳ ngẫu nhiên (mạnh hơn ở đêm mưa bão)
            float gustSample = Mathf.PerlinNoise(_noiseSeed + 73.1f, t * 0.85f);
            float gustDip = gustSample > 0.78f ? -((gustSample - 0.78f) / 0.22f) * (0.45f + _currentRainAgitation * 0.55f) : 0f;

            float effectiveVariation = intensityVariation * (1f + _currentRainAgitation * stormFlickerBoost);
            float flickerFactor = 1f + (combinedWave + gustDip) * effectiveVariation;

            // Cộng dồn xung bùng sáng (ví dụ khi kích hoạt Bùa Soi Bóng)
            float flareMultiplier = EvaluateFlareMultiplier(dt);
            float finalIntensity = Mathf.Max(0.05f, _currentBaseIntensity * flickerFactor * flareMultiplier);

            // Chuyển nhẹ sắc ấm giữa WarmGold và hổ phách sâu khi đèn chao xuống
            float colorT = Mathf.Clamp01((0.5f - combinedWave * 0.5f) * colorShiftStrength);
            Color finalColor = Color.Lerp(warmLampColor, deepEmberColor, colorT);

            if (oilLampLight != null)
            {
                oilLampLight.intensity = finalIntensity;
                oilLampLight.color = finalColor;

                if (oilLampLight.lightType == Light2D.LightType.Point)
                {
                    float radiusScale = 1f + combinedWave * radiusVariation + (flareMultiplier - 1f) * 0.25f;
                    oilLampLight.pointLightOuterRadius = Mathf.Max(0.2f, _baseOuterRadius * radiusScale);
                }
            }

            UpdateUiLampGlow(flickerFactor, flareMultiplier, finalColor);
        }

        /// <summary>
        /// Kích hoạt ngọn đèn dầu bùng sáng tạm thời (ví dụ lúc người chơi dùng Bùa Soi Bóng).
        /// </summary>
        public void TriggerFlare(float boostMultiplier = 1.45f, float duration = 0.9f)
        {
            _flareBoostMultiplier = Mathf.Max(1f, boostMultiplier);
            _flareDuration = Mathf.Max(0.1f, duration);
            _flareTimer = _flareDuration;
        }

        /// <summary>
        /// Thiết lập cường độ đèn dầu nền thủ công (hữu ích khi test Inspector hoặc sự kiện cốt truyện).
        /// </summary>
        public void SetBaseIntensity(float newBaseIntensity, bool instant = false)
        {
            baseIntensity = Mathf.Max(0.05f, newBaseIntensity);
            _targetBaseIntensity = baseIntensity;
            if (instant)
            {
                _currentBaseIntensity = baseIntensity;
            }
        }

        private void HandleNightStarted(int nightNumber)
        {
            ApplyNightConfig(nightNumber, instant: false);
        }

        /// <summary>
        /// Đọc thông số ánh sáng từ NightConfigSO (dữ liệu chuẩn 5 đêm trong GameDatabaseSO).
        /// </summary>
        private void ApplyNightConfig(int nightNumber, bool instant)
        {
            if (GameManager.Instance == null || GameManager.Instance.Database == null)
            {
                return;
            }

            NightConfigSO config = GameManager.Instance.Database.GetNightConfig(nightNumber);
            if (config == null)
            {
                return;
            }

            _targetBaseIntensity = Mathf.Max(0.1f, config.oilLampIntensity);
            _targetRainAgitation = Mathf.Clamp01(config.rainIntensity);

            _targetAmbientColor = config.ambientLightColor;
            _targetAmbientIntensity = Mathf.Max(0.05f, config.ambientLightIntensity);
            _hasAmbientTarget = true;

            if (instant)
            {
                _currentBaseIntensity = _targetBaseIntensity;
                _currentRainAgitation = _targetRainAgitation;

                if (ambientGlobalLight != null)
                {
                    ambientGlobalLight.color = _targetAmbientColor;
                    ambientGlobalLight.intensity = _targetAmbientIntensity;
                }
            }
        }

        private float EvaluateFlareMultiplier(float dt)
        {
            if (_flareTimer <= 0f || _flareDuration <= 0f)
            {
                return 1f;
            }

            _flareTimer = Mathf.Max(0f, _flareTimer - dt);
            float normalized = _flareTimer / _flareDuration;
            // Bùng nhanh lên đỉnh rồi dịu dần mượt mà
            float envelope = Mathf.Sin(normalized * Mathf.PI * 0.5f);
            return Mathf.Lerp(1f, _flareBoostMultiplier, envelope);
        }

        private void UpdateUiLampGlow(float flickerFactor, float flareMultiplier, Color lampColor)
        {
            if (uiLampGlowGraphic == null)
            {
                return;
            }

            float intensityRatio = baseIntensity > 0.001f ? (_currentBaseIntensity / baseIntensity) : 1f;
            float alpha = Mathf.Clamp01(uiGlowBaseAlpha * intensityRatio * flickerFactor * flareMultiplier);
            uiLampGlowGraphic.color = new Color(lampColor.r, lampColor.g, lampColor.b, alpha);

            float scaleFactor = 1f + (flickerFactor - 1f) * (uiGlowScalePulse / Mathf.Max(0.01f, intensityVariation))
                                   + (flareMultiplier - 1f) * 0.12f;
            scaleFactor = Mathf.Clamp(scaleFactor, 0.88f, 1.25f);
            uiLampGlowGraphic.rectTransform.localScale = _uiGlowInitialScale * scaleFactor;
        }
    }
}
