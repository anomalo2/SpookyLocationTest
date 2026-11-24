#ifndef SAMPLE_AMBIENT_PROBE
#define SAMPLE_AMBIENT_PROBE

#include "Packages/com.unity.render-pipelines.core/ShaderLibrary/AmbientProbe.hlsl"

void AmbientProbe_float(float3 NormalWS, out float3 Ambient){
    Ambient = SampleSH(normalize(NormalWS));
}
#endif
