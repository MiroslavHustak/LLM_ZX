#pragma once
#ifdef __cplusplus
extern "C" {
#endif

__declspec(dllexport)
void flash_attention_forward(
    const float* query,
    const float* key,
    const float* value,
    int batch,
    int heads,
    int seq,
    int head_dim,
    float* output
);

#ifdef __cplusplus
}
#endif