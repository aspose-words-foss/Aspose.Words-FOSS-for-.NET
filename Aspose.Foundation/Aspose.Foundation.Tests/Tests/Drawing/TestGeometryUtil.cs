// Copyright (c) 2001-2026 Aspose Pty Ltd. All Rights Reserved.

using System.Drawing;
using Aspose.Drawing;
using NUnit.Framework;

namespace Aspose.Tests.Drawing
{
    [TestFixture]
    public class TestGeometryUtil
    {
        /// <summary>
        /// Rotations by multiples of 90 degrees only swap and mirror coordinates, so the results are exact.
        /// </summary>
        [TestCase(0.0, 0.0, 0.0, 100.0, 50.0)]
        [TestCase(90.0, 25.0, -25.0, 50.0, 100.0)]
        [TestCase(180.0, 0.0, 0.0, 100.0, 50.0)]
        [TestCase(270.0, 25.0, -25.0, 50.0, 100.0)]
        [TestCase(-90.0, 25.0, -25.0, 50.0, 100.0)]
        [TestCase(450.0, 25.0, -25.0, 50.0, 100.0)]
        [TestCase(-720.0, 0.0, 0.0, 100.0, 50.0)]
        public void TestRotatedBoundsQuadrants(double angle, double x, double y, double width, double height)
        {
            RectangleF bounds = GeometryUtil.GetRotatedRectangleBounds(new RectangleF(0, 0, 100, 50), (float)angle);

            Assert.That(bounds.X, Is.EqualTo((float)x));
            Assert.That(bounds.Y, Is.EqualTo((float)y));
            Assert.That(bounds.Width, Is.EqualTo((float)width));
            Assert.That(bounds.Height, Is.EqualTo((float)height));
        }

        [TestCase(45.0, -3.0330086, -28.033009, 106.06601, 106.06601)]
        [TestCase(30.0, -5.8012695, -21.650635, 111.60254, 93.30127)]
        [TestCase(359.9, -0.043560028, -0.08723271, 100.08713, 50.17447)]
        [TestCase(-123.4, 1.6047668, -30.504417, 96.79047, 111.00883)]
        public void TestRotatedBounds(double angle, double x, double y, double width, double height)
        {
            RectangleF bounds = GeometryUtil.GetRotatedRectangleBounds(new RectangleF(0, 0, 100, 50), (float)angle);

            Assert.That(bounds.X, Is.EqualTo(x).Within(1e-4));
            Assert.That(bounds.Y, Is.EqualTo(y).Within(1e-4));
            Assert.That(bounds.Width, Is.EqualTo(width).Within(1e-4));
            Assert.That(bounds.Height, Is.EqualTo(height).Within(1e-4));
        }

        /// <summary>
        /// With the y axis pointing down, a positive angle turns the rectangle clockwise about its center.
        /// </summary>
        [Test]
        public void TestRotatedPointsDirection()
        {
            PointF[] points = GeometryUtil.GetRotatedRectanglePoints(new RectangleF(0, 0, 100, 50), 90);

            // The top left corner goes to the top right of the rotated rectangle.
            Assert.That(points[0].X, Is.EqualTo(75f));
            Assert.That(points[0].Y, Is.EqualTo(-25f));
            Assert.That(points[1].X, Is.EqualTo(75f));
            Assert.That(points[1].Y, Is.EqualTo(75f));
        }
    }
}
