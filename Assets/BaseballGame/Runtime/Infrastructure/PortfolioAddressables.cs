using System;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;

namespace PortfolioBaseball.Infrastructure
{
    /// <summary>
    /// Small Addressables facade that makes handle ownership explicit.
    /// Every successful Load must be paired with Release.
    /// </summary>
    public sealed class PortfolioAddressables
    {
        public AsyncOperationHandle<T> LoadAssetAsync<T>(AssetReferenceT<T> reference)
            where T : UnityEngine.Object
        {
            return reference.LoadAssetAsync<T>();
        }

        public void Release<T>(AsyncOperationHandle<T> handle)
        {
            if (handle.IsValid())
                Addressables.Release(handle);
        }

        public AsyncOperationHandle<GameObject> InstantiateAsync(
            AssetReferenceGameObject reference,
            Transform parent = null)
        {
            return reference.InstantiateAsync(parent);
        }

        public void ReleaseInstance(GameObject instance)
        {
            if (instance != null)
                Addressables.ReleaseInstance(instance);
        }
    }
}
