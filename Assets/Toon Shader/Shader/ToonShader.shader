Shader "Custom/ToonShader"
{
    Properties
    {
        [MainColor] _BaseColor("Base Color", Color) = (1, 1, 1, 1)
        _SpecularTint("Tint", Color) = (1, 1, 1, 1)
        _RimTint("Tint", Color) = (1, 1, 1, 1)
        _ShadowTint("Tint", Color) = (0.2, 0.2, 0.2, 1)
        _OutlineColor("Outline Color", Color) = (0, 0, 0, 1)
        [MainTexture] _BaseMap("Base Map", 2D) = "white"
        _NormalMap("Normal Map", 2D) = "bump"
        _FormShadowRamp("Ramp", 2D) = "white"
        _ShadowPattern("Pattern", 2D) = "white"
        _AplhaClippingThreshold("Aplha Clipping Threshold", Float) = 0.5
        _LightBandSteps("Light Band Steps", Integer) = 4
        _SpecularSize("Size", Float) = 0.25
        _SpecularPower("Power", Float) = 2
        _RimEdgePower("Edge Power", Float) = 2
        _RimLightPower("Light Power", Float) = 2
        _RimIntensity("Intensity", Float) = 1
        _RimMin("Rim SmoothStep Min", Float) = 0.2
        _RimMax("Rim SmoothStep Max", Float) = 0.8
        _ShadowMin("Shadow SmoothStep Min", Float) = 0.5
        _ShadowMax("Shadow SmoothStep Max", Float) = 1
        _OutlineThickness("Thickness", Float) = 1
        _OutlineDistanceFactor("Distance Factor", Float) = 1

        // Enables
        _EnableFormShadow("Enable Form Shadow", Integer) = 1
        _EnableSpecular("Enable Specular", Integer) = 1
        _EnableSpecularShadowInfluence("Shadow Influence", Integer) = 1
        _EnableRim("Enable Rim", Integer) = 1
        _EnableRimShadowInfluence("Shadow Influence", Integer) = 1
        _EnableShadow("Enable Shadow", Integer) = 1
        _EnableOutline("Enable Outline", Integer) = 1
    }

    SubShader
    {
        Tags { "RenderType" = "Opaque" "RenderPipeline" = "UniversalPipeline" }
        Cull Back
        ZWrite On
        ZTest LEqual

        Pass
        {
            Tags { "LightMode" = "UniversalForward" }

            HLSLPROGRAM

            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS
            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS_CASCADE
            #pragma multi_compile _ _SHADOWS_SOFT


            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"

            struct Attributes
            {
                float4 positionOS : POSITION;
                float3 normalLS : NORMAL;
                float4 tangentLS  : TANGENT;
                float2 uv : TEXCOORD0;
            };

            struct Varyings
            {
                float4 positionHCS : SV_POSITION;
                float3 normalWS : TEXCOORD0;
                float3 tangentWS   : TEXCOORD1;
                float3 bitangentWS : TEXCOORD2;
                float2 uv : TEXCOORD3;
                float3 positionWS : TEXCOORD4;
                float4 shadowCoord : TEXCOORD5;
                float3 viewDir : TEXCOORD6;
            };

            TEXTURE2D(_BaseMap);
            SAMPLER(sampler_BaseMap);

            TEXTURE2D(_NormalMap);
            SAMPLER(sampler_NormalMap);

            TEXTURE2D(_FormShadowRamp);
            SAMPLER(sampler_FormShadowRamp);

            TEXTURE2D(_ShadowPattern);
            SAMPLER(sampler_ShadowPattern);

            CBUFFER_START(UnityPerMaterial)
                half4 _BaseColor;
                float4 _BaseMap_ST;
                float4 _NormalMap_ST;
                float4 _FormShadowRamp_ST;
                float4 _ShadowPattern_ST;
                float _AplhaClippingThreshold;
                int _LightBandSteps;
                half4 _SpecularTint;
                float _SpecularSize;
                float _SpecularPower;
                half4 _RimTint;
                float _RimEdgePower;
                float _RimLightPower;
                float _RimIntensity;
                float _RimMin;
                float _RimMax;
                float _ShadowMin;
                float _ShadowMax;
                half4 _ShadowTint;

                // Enables
                int _EnableFormShadow;
                int _EnableSpecular;
                int _EnableSpecularShadowInfluence;
                int _EnableRim;
                int _EnableRimShadowInfluence;
                int _EnableShadow;
            CBUFFER_END

            Varyings vert(Attributes IN)
            {
                Varyings OUT;
                OUT.positionHCS = TransformObjectToHClip(IN.positionOS.xyz);
                //OUT.normalWS = TransformObjectToWorldNormal(IN.normalLS);
                OUT.uv = TRANSFORM_TEX(IN.uv, _BaseMap);
                OUT.positionWS = TransformObjectToWorld(IN.positionOS.xyz);
                OUT.shadowCoord = TransformWorldToShadowCoord(OUT.positionWS);
                OUT.viewDir = GetWorldSpaceNormalizeViewDir(OUT.positionWS.xyz);

                VertexNormalInputs normalInputs = GetVertexNormalInputs(IN.normalLS, IN.tangentLS);
                OUT.normalWS = normalInputs.normalWS;
                OUT.tangentWS = normalInputs.tangentWS;
                OUT.bitangentWS = normalInputs.bitangentWS;
                return OUT;
            }
            
            half3 FormShadow(float NdotL) {
                if (_EnableFormShadow == 0) return 1;

                // NdotL = saturate(NdotL);
                NdotL = NdotL * 0.5 + 0.5; // Half-Lambert

                float steps = (float)max(2, _LightBandSteps);
                half bandedLight = floor(NdotL * steps) / (steps - 1.0);

                half3 ramp = SAMPLE_TEXTURE2D(_FormShadowRamp, sampler_FormShadowRamp, float2(NdotL, 0.5)).rgb;

                return bandedLight;
            }
            float CastShadow(float NdotL, float4 shadowCoord) {
                if (_EnableShadow == 0) return 1.0;
                
                ShadowSamplingData shadowSamplingData = GetMainLightShadowSamplingData();
                float shadowStrength = GetMainLightShadowStrength();
                float shadowAtten = SampleShadowmap(shadowCoord, TEXTURE2D_ARGS(_MainLightShadowmapTexture, sampler_MainLightShadowmapTexture), shadowSamplingData, shadowStrength, false);

                NdotL = NdotL * 0.5 + 0.5;

                float lightTerm = NdotL * shadowAtten;
                return smoothstep(_ShadowMin, _ShadowMax, lightTerm);
            }
            half3 RimLight(float3 N, float3 L, float3 V) {
                if (_EnableRim == 0) return 0;

                float rim = 1.0 - saturate(dot(N, V));
                float lightTerm = saturate(dot(N, L));
                rim = pow(rim, _RimEdgePower) * pow(lightTerm, _RimLightPower);
                return smoothstep(_RimMin, _RimMax, rim) * _RimTint.rgb * _RimIntensity;
            }
            half3 SpecularLight(float3 N, float3 H) {
                if (_EnableSpecular == 0) return 0;

                float specDot = max(dot(N, H), 0.0);
                float specular = pow(specDot, _SpecularPower);
                float hardSpecular = step(1.0 - _SpecularSize, specular);
                return hardSpecular * _SpecularTint.rgb;
            }

            half4 frag(Varyings IN) : SV_Target
            {
                half4 color = SAMPLE_TEXTURE2D(_BaseMap, sampler_BaseMap, IN.uv) * _BaseColor;
                if (color.a < _AplhaClippingThreshold) discard;

                // Normal Mapping
                // Sample & unpack normal map (tangent space)
                float _NormalScale = 1.0;
                half4 normalSample = SAMPLE_TEXTURE2D(_NormalMap, sampler_NormalMap, IN.uv);
                half3 normalTS = UnpackNormalScale(normalSample, _NormalScale);

                // Build TBN matrix
                float3x3 TBN = float3x3(
                    normalize(IN.tangentWS),
                    normalize(IN.bitangentWS),
                    normalize(IN.normalWS)
                );
                
                float4 shadowCoord = TransformWorldToShadowCoord(IN.positionWS);
                Light mainLight = GetMainLight(shadowCoord);

                float3 N = normalize(mul(normalTS, TBN));
                float3 L = normalize(mainLight.direction);
                float3 V = normalize(IN.viewDir);
                float3 H = normalize(L + V);

                // Lighting
                half NdotL = dot(N, L);

                // Form Shadow Bands
                half3 formShadow = FormShadow(NdotL);
                
                // Shadow
                float castShadow = CastShadow(NdotL, shadowCoord);

                // Specular Highlight
                half3 specular = SpecularLight(N, H);
                if (_EnableSpecularShadowInfluence == 1) specular *= castShadow;
                
                // Rim Light
                half3 rim = RimLight(N, L, V);
                if (_EnableRimShadowInfluence == 1) rim *= castShadow;

                // Light Calculation
                half3 light = (formShadow * castShadow) * mainLight.color;
                light += specular;
                light += rim;
                light += (half3)unity_AmbientSky;

                half3 litColor = color.rgb * light;

                // Final Result
                half3 finalColor = litColor;

                return half4(finalColor, color.a);
            }
            ENDHLSL
        }

        Pass
        {
            Name "Outline"
            Tags { "LightMode"="SRPDefaultUnlit" }

            Cull Front
            ZWrite On
            ZTest LEqual

            HLSLPROGRAM
            #pragma vertex vertOutline
            #pragma fragment fragOutline

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            CBUFFER_START(UnityPerMaterial)
                float4 _OutlineColor;
                float  _OutlineThickness;
                int _EnableOutline;
            CBUFFER_END

            float _OutlineDistanceFactor;

            struct Attributes
            {
                float4 positionOS : POSITION;
                float3 normalOS   : NORMAL;
            };

            struct Varyings
            {
                float4 positionHCS : SV_POSITION;
            };

            float4 InvertedHullViewSpace(float3 positionOS, float3 normalOS) {
                float3 positionWS = TransformObjectToWorld(positionOS);
                float3 normalWS = TransformObjectToWorldNormal(normalOS);
                float3 cameraPosWS = GetCameraPositionWS();

                float3 positionVS = TransformWorldToView(positionWS);
                float3 normalVS = normalize(mul((float3x3)UNITY_MATRIX_V, normalWS));

                float dist = -positionVS.z;
                float scaledWidth = _OutlineThickness * (1.0 + dist * _OutlineDistanceFactor);


                float scale = dist * _OutlineDistanceFactor;

                positionVS += normalVS * scaledWidth;
                return mul(UNITY_MATRIX_P, float4(positionVS, 1.0));
            }

            float4 InvertedHullClipSpace(float3 positionOS, float3 normalOS) {
                float4 positionCS = TransformObjectToHClip(positionOS);

                // Perspective-correct screen-space normal
                float3 normalWS = TransformObjectToWorldNormal(normalOS);
                float3 normalVS = mul((float3x3)UNITY_MATRIX_V, normalWS);

                // Project normal to clip direction
                float2 offset = normalize(normalVS.xy);

                // Make it resolution independent
                float2 pixelSize = 1.0 / _ScreenParams.xy;
                positionCS.xy += offset * _OutlineThickness * positionCS.w * pixelSize.y;

                return positionCS;
            }

            Varyings vertOutline(Attributes IN)
            {
                Varyings OUT;

                OUT.positionHCS = InvertedHullViewSpace(IN.positionOS.xyz, IN.normalOS);

                return OUT;
            }

            half4 fragOutline(Varyings IN) : SV_Target
            {
                if (_EnableOutline == 0) discard;
                return _OutlineColor;
            }

            ENDHLSL
        }
        
        UsePass "Universal Render Pipeline/Lit/ShadowCaster"
    }

    CustomEditor "CustomToon.Toon_MaterialEditor"
}
