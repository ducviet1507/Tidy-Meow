Shader "Custom/URP/TimerSignedDistanceProgressShader" {
	Properties {
		_MainTex ("Sprite Texture", 2D) = "white" {}
		_Color ("Tint", Vector) = (1,1,1,1)
		_TrackColor ("Track Color", Vector) = (0.2,0.25,0.3,1)
		_FillColor ("Fill Color", Vector) = (1,1,1,1)
		_FillTex ("Fill Texture", 2D) = "white" {}
		_Progress ("Progress (0-1)", Range(0, 1)) = 0.5
		[Header(Outer Edge)] _HalfWidthOuter ("Half Width Outer", Float) = 3
		_HalfHeightOuter ("Half Height Outer", Float) = 0.7
		_OuterRadius ("Outer Radius", Float) = 0.5
		[Header(Inner Edge)] _HalfWidthInner ("Half Width Inner", Float) = 3
		_HalfHeightInner ("Half Height Inner", Float) = 1
		_InnerRadius ("Inner Radius", Float) = 0.35
		_Feather ("Edge Feather", Range(0, 0.1)) = 0.02
		[HideInInspector] _RendererColor ("RendererColor", Vector) = (1,1,1,1)
		[HideInInspector] _Flip ("Flip", Vector) = (1,1,1,1)
		[HideInInspector] [PerRendererData] _AlphaTex ("External Alpha", 2D) = "white" {}
		[HideInInspector] [PerRendererData] _EnableExternalAlpha ("Enable External Alpha", Float) = 0
	}
	//DummyShaderTextExporter
	SubShader{
		Tags { "RenderType"="Opaque" }
		LOD 200

		Pass
		{
			HLSLPROGRAM
			#pragma vertex vert
			#pragma fragment frag

			float4x4 unity_MatrixMVP;

			struct Vertex_Stage_Input
			{
				float3 pos : POSITION;
			};

			struct Vertex_Stage_Output
			{
				float4 pos : SV_POSITION;
			};

			Vertex_Stage_Output vert(Vertex_Stage_Input input)
			{
				Vertex_Stage_Output output;
				output.pos = mul(unity_MatrixMVP, float4(input.pos, 1.0));
				return output;
			}

			Texture2D<float4> _MainTex;
			SamplerState sampler_MainTex;
			float4 _Color;

			struct Fragment_Stage_Input
			{
				float2 uv : TEXCOORD0;
			};

			float4 frag(Fragment_Stage_Input input) : SV_TARGET
			{
				return _MainTex.Sample(sampler_MainTex, float2(input.uv.x, input.uv.y)) * _Color;
			}

			ENDHLSL
		}
	}
	Fallback "Sprites/Default"
}