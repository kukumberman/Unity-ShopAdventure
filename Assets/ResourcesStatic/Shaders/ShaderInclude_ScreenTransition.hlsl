void AlphaBlend_float(float4 source, float4 destination, out float4 color)
{
    color = source * source.a + destination * (1 - source.a);
}

#ifndef PI
#define PI 3.141592653589793
#endif

#ifndef E
#define E 2.718281828459045
#endif

float gaussianFormula(int x, int y, float spread)
{
    float sigmaSqu = spread * spread;
    float result = (1.0 / sqrt(2.0 * PI * sigmaSqu)) * pow(E, -(float(x * x) + float(y * y)) / (2.0 * sigmaSqu));
    return result;
}

void GaussianBlur_float(UnityTexture2D tex, float2 texResolution, float2 uv, int kernel, float spread, out float3 result)
{
    int upper = (kernel - 1) / 2;
    int lower = -upper;

    float kernelSum = 0.0;

    float2 texelSize = float2(1 / texResolution);

    result = float3(0, 0, 0);

    for (int x = lower; x <= upper; x++)
    {
        for (int y = lower; y <= upper; y++)
        {
            float gaussian = gaussianFormula(x, y, spread);
            kernelSum += gaussian;
            float2 offset = float2(texelSize.x * float(x), texelSize.y * float(y));
            result += gaussian * SAMPLE_TEXTURE2D(tex.tex, tex.samplerstate, uv + offset).xyz;
        }
    }

    result /= kernelSum;
}
