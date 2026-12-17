// SPDX-License-Identifier: MIT OR Apache-2.0

using UnityEditor;
using UnityEngine;

namespace VRCLearn.Example
{
    internal static class PackageExample
    {
        [MenuItem("Tools/VRCLearn/Package Example")]
        private static void ShowVersion()
        {
            EditorUtility.DisplayDialog("VRCLearn Package Example",
                $"Package installed successfully in Unity {Application.unityVersion}.", "OK");
        }
    }
}
