// SPDX-FileCopyrightText: Copyright 2026 Reality Design Lab <dev@reality.design>
// SPDX-License-Identifier: MIT

using System.Linq;
using NUnit.Framework;
using UnityEditor;

namespace HoloKit.UI.Tests
{
    /// CameraOffset places the eyes in Stereo: an error in it moves every virtual object by the same amount.
    public class PhoneModelListTests
    {
        const string IOSPhoneModelListGuid = "97e080f80a8ae49d78e255ae53b17e11";

        /// CameraOffset runs from the main camera, the one ARKit tracks with, to the middle of the phone's far
        /// long edge: the edge the phone stands on in HoloKit X, whose eye point (MrOffset) is fixed relative to
        /// it. Measurements from Apple's dimensional drawings (developer.apple.com/accessories/
        /// dimensional-drawings, 2026-11; iPhone 11 series and SE 2 from the 2021 Accessory Design Guidelines):
        /// product width and length, the main camera's centre in the rear view (from the long side, from the
        /// top edge), its keep-out cone tip to the front glass, and the housing to display active area border.
        /// The main camera is the lens with the ~80 degree keep-out cone: its position differs between models
        /// (iPhone 12 Pro top left, 12 Pro Max bottom left), and the old table had the ultra wide on the
        /// iPhone 12 and 13 and other models' values on 13 of them.
        [TestCase("iPhone12,1", 75.72f, 150.91f, 12.48f, 12.48f, 6.6f, 5.57f, TestName = "iPhone 11 (iPhone12,1)")]
        [TestCase("iPhone12,3", 71.36f, 143.99f, 12.04f, 12.04f, 5.91f, 4.52f, TestName = "iPhone 11 Pro (iPhone12,3)")]
        [TestCase("iPhone12,5", 77.84f, 157.95f, 12.04f, 12.04f, 5.91f, 4.52f, TestName = "iPhone 11 Pro Max (iPhone12,5)")]
        [TestCase("iPhone12,8", 67.27f, 138.44f, 10.44f, 10.24f, 5.31f, 4.38f, TestName = "iPhone SE 2nd Gen (iPhone12,8)")]
        [TestCase("iPhone13,2", 71.52f, 146.71f, 12.73f, 27.01f, 5.01f, 3.47f, TestName = "iPhone 12 (iPhone13,2)")]
        [TestCase("iPhone13,1", 64.21f, 131.5f, 10.67f, 24.95f, 5.01f, 3.27f, TestName = "iPhone 12 Mini (iPhone13,1)")]
        [TestCase("iPhone13,3", 71.52f, 146.71f, 12.16f, 12.16f, 5.51f, 3.47f, TestName = "iPhone 12 Pro (iPhone13,3)")]
        [TestCase("iPhone13,4", 78.07f, 160.84f, 13.43f, 30.9f, 5.91f, 3.47f, TestName = "iPhone 12 Pro Max (iPhone13,4)")]
        [TestCase("iPhone14,5", 71.52f, 146.7f, 24.24f, 24.24f, 6.33f, 3.47f, TestName = "iPhone 13 (iPhone14,5)")]
        [TestCase("iPhone14,4", 64.21f, 131.5f, 23.21f, 23.21f, 6.33f, 3.27f, TestName = "iPhone 13 Mini (iPhone14,4)")]
        [TestCase("iPhone14,2", 71.52f, 146.71f, 13.43f, 31.35f, 7.27f, 3.47f, TestName = "iPhone 13 Pro (iPhone14,2)")]
        [TestCase("iPhone14,3", 78.07f, 160.84f, 13.43f, 31.35f, 7.27f, 3.47f, TestName = "iPhone 13 Pro Max (iPhone14,3)")]
        [TestCase("iPhone14,6", 67.27f, 138.44f, 10.44f, 10.24f, 5.31f, 4.38f, TestName = "iPhone SE 3rd Gen (iPhone14,6)")]
        [TestCase("iPhone14,7", 71.52f, 146.71f, 24.63f, 24.63f, 8.75f, 3.47f, TestName = "iPhone 14 (iPhone14,7)")]
        [TestCase("iPhone14,8", 78.07f, 160.84f, 25.3f, 25.3f, 8.76f, 3.47f, TestName = "iPhone 14 Plus (iPhone14,8)")]
        [TestCase("iPhone15,2", 71.45f, 147.46f, 14.28f, 33.52f, 7.84f, 3.19f, TestName = "iPhone 14 Pro (iPhone15,2)")]
        [TestCase("iPhone15,3", 77.58f, 160.71f, 14.28f, 33.52f, 7.8f, 3.19f, TestName = "iPhone 14 Pro Max (iPhone15,3)")]
        [TestCase("iPhone15,4", 71.63f, 147.64f, 25.64f, 25.64f, 6.9f, 3.27f, TestName = "iPhone 15 (iPhone15,4)")]
        [TestCase("iPhone15,5", 77.76f, 160.89f, 25.64f, 25.64f, 6.9f, 3.27f, TestName = "iPhone 15 Plus (iPhone15,5)")]
        [TestCase("iPhone16,1", 70.6f, 146.61f, 14.17f, 33.41f, 7.59f, 2.76f, TestName = "iPhone 15 Pro (iPhone16,1)")]
        [TestCase("iPhone16,2", 76.73f, 159.86f, 14.17f, 33.41f, 7.73f, 2.76f, TestName = "iPhone 15 Pro Max (iPhone16,2)")]
        [TestCase("iPhone17,3", 71.63f, 147.64f, 13.62f, 31.34f, 6.9f, 3.27f, TestName = "iPhone 16 (iPhone17,3)")]
        [TestCase("iPhone17,4", 77.76f, 160.89f, 13.62f, 31.34f, 6.9f, 3.27f, TestName = "iPhone 16 Plus (iPhone17,4)")]
        [TestCase("iPhone17,1", 71.45f, 149.61f, 14.17f, 33.41f, 7.97f, 2.44f, TestName = "iPhone 16 Pro (iPhone17,1)")]
        [TestCase("iPhone17,2", 77.58f, 163.03f, 14.17f, 33.41f, 7.97f, 2.36f, TestName = "iPhone 16 Pro Max (iPhone17,2)")]
        [TestCase("iPhone17,5", 71.52f, 146.71f, 13.32f, 13.32f, 6.08f, 3.47f, TestName = "iPhone 16e (iPhone17,5)")]
        [TestCase("iPhone18,3", 71.45f, 149.61f, 13.62f, 31.34f, 7.01f, 2.44f, TestName = "iPhone 17 (iPhone18,3)")]
        [TestCase("iPhone18,4", 74.7f, 156.18f, 16.29f, 16.29f, 6.92f, 2.58f, TestName = "iPhone Air (iPhone18,4)")]
        [TestCase("iPhone18,1", 71.85f, 150.01f, 14.37f, 33.61f, 8.86f, 2.64f, TestName = "iPhone 17 Pro (iPhone18,1)")]
        [TestCase("iPhone18,2", 77.98f, 163.43f, 14.37f, 33.61f, 8.85f, 2.56f, TestName = "iPhone 17 Pro Max (iPhone18,2)")]
        [TestCase("iPhone19,1", 71.85f, 150.01f, 14.37f, 33.61f, 7.81f, 2.64f, TestName = "iPhone 18 Pro (iPhone19,1)")]
        [TestCase("iPhone19,2", 71.85f, 150.01f, 14.37f, 33.61f, 7.81f, 2.64f, TestName = "iPhone 18 Pro (iPhone19,2)")]
        [TestCase("iPhone19,3", 77.98f, 163.43f, 14.37f, 33.61f, 7.81f, 2.56f, TestName = "iPhone 18 Pro Max (iPhone19,3)")]
        [TestCase("iPhone19,7", 77.98f, 163.43f, 14.37f, 33.61f, 7.81f, 2.56f, TestName = "iPhone 18 Pro Max (iPhone19,7)")]
        public void CameraOffsetFollowsAppleDrawing(string model, float width, float length, float fromSide,
            float fromTop, float coneDepth, float border)
        {
            var list = AssetDatabase.LoadAssetAtPath<PhoneModelList>(AssetDatabase.GUIDToAssetPath(IOSPhoneModelListGuid));
            var specs = list.PhoneModels.Single(p => p.ModelName == model).ModelSpecs;
            Assert.That(specs.CameraOffset.x * 1000, Is.EqualTo(length / 2 - fromTop).Within(.01f), "camera -> middle of the long axis");
            Assert.That(specs.CameraOffset.y * 1000, Is.EqualTo(fromSide - width).Within(.01f), "camera -> far long edge");
            Assert.That(specs.CameraOffset.z * 1000, Is.EqualTo(-coneDepth).Within(.01f), "camera -> front glass");
            Assert.That(specs.ScreenBottomBorder * 1000, Is.EqualTo(border).Within(.01f), "housing -> display active area");
        }
    }
}
