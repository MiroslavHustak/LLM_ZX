#include "flash_attention.h"
#include <cuda_runtime.h>

__global__ void dummy_attention_kernel(const float* q, const float* k, const float* v, float* out, int size) {
    int idx = blockIdx.x * blockDim.x + threadIdx.x;
    if (idx < size) {
        out[idx] = q[idx] + k[idx] + v[idx];
    }
}

extern "C" __declspec(dllexport)
void flash_attention_forward(const float* q, const float* k, const float* v,
                              int batch, int heads, int seq, int head_dim,
                              float* out) {
    int total = batch * heads * seq * head_dim;
    int blockSize = 256;
    int numBlocks = (total + blockSize - 1) / blockSize;
    dummy_attention_kernel<<<numBlocks, blockSize>>>(q, k, v, out, total);
    cudaDeviceSynchronize();
}