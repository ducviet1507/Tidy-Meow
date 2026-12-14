Shader "Custom/JapaneseSun" {
	Properties {
		_RayColor ("Ray Color", Vector) = (1,0.5,0.3,0.8)
		_BackgroundColor ("Background Color", Vector) = (1,1,1,0)
		_RayCount ("Ray Count", Range(8, 32)) = 16
		_RayLength ("Ray Length", Range(0.01, 1)) = 0.7
		_RayWidth ("Ray Width", Range(0.01, 1)) = 0.05
		_RotationSpeed ("Rotation Speed", Range(-5, 5)) = 0.5
		_RaySoftness ("Ray Softness", Range(0.01, 1)) = 0.05
		_RaySharpness ("Ray Sharpness", Range(0.01, 1)) = 0.5
		_Intensity ("Intensity", Range(0.5, 3)) = 1.5
	}
	//DummyShaderTextExporter
	SubShader{
		Tags { "RenderType" = "Opaque" }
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

			float4 frag(Vertex_Stage_Output input) : SV_TARGET
			{
				return float4(1.0, 1.0, 1.0, 1.0); // RGBA
			}

			ENDHLSL
		}
	}
	Fallback "Sprites/Default"
}