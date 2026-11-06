// Copyright (c) 2001-2026 Aspose Pty Ltd. All Rights Reserved.
// 01/10/2011 by Dmitry Burov
// 14/05/2011 by Alexey Titov

// Ignore Spelling: bezier

using System;
using System.Drawing;
using Aspose.Collections;

namespace Aspose.Drawing
{
    public static class GeometryUtil
    {
        /// <summary>
        /// Calculates the center point of the rectangle.
        /// </summary>
        public static PointF GetCenterPoint(RectangleF rect)
        {
            return new PointF(rect.X + (float)(rect.Width / 2.0f), rect.Y + (float)(rect.Height / 2.0f)); // Casting for Java.
        }

        /// <summary>
        /// Gets the specified rectangle points in array.
        /// </summary>
        public static PointF[] GetRectPoints(RectangleF rect)
        {
            return new PointF[] {
                new PointF(rect.Left, rect.Top),
                new PointF(rect.Right, rect.Top),
                new PointF(rect.Right, rect.Bottom),
                new PointF(rect.Left, rect.Bottom)
            };
        }

        /// <summary>
        /// Calculates the bounding rectangle for the specified rectangle rotated by specified angle in degrees.
        /// </summary>
        public static RectangleF GetRotatedRectangleBounds(RectangleF rect, float angle)
        {
            return GetBounds(GetRotatedRectanglePoints(rect, angle));
        }

        /// <summary>
        /// Gets the bounding rectangle for specified array of points.
        /// </summary>
        public static RectangleF GetBounds(PointF[] rectPoints)
        {
            return GetBounds(null, rectPoints);
        }

        private static RectangleF GetBounds(PointFList list, PointF[] array)
        {
            // WORDSNET-7424.
            // Return RectangleF.Empty as bound for empty rectangle.
            if ((list == null) && (array == null))
                return RectangleF.Empty;

            int pointCount = (list != null) ? list.Count : array.Length;
            if (pointCount == 0)
                return RectangleF.Empty;

            PointF point0 = (list != null) ? list[0] : array[0];
            float maxX = point0.X;
            float minX = maxX;
            float maxY = point0.Y;
            float minY = maxY;

            for (int i = 1; i < pointCount; i++)
            {
                PointF point = (list != null) ? list[i] : array[i];

                if (point.X > maxX)
                    maxX = point.X;
                else if (point.X < minX)
                    minX = point.X;

                if (point.Y > maxY)
                    maxY = point.Y;
                else if (point.Y < minY)
                    minY = point.Y;
            }

            return new RectangleF(minX, minY, maxX - minX, maxY - minY);
        }

        /// <summary>
        /// Gets the array of points of the specified rectangle rotated by the specified angle in degrees.
        /// </summary>
        /// <remarks>
        /// The rectangle is rotated about its center; with the y axis pointing down, a positive angle turns it clockwise.
        /// Multiples of 90 degrees use exact sines and cosines, so that such rotations only swap and mirror coordinates
        /// relative to the center (and a full turn returns the points unchanged).
        /// </remarks>
        public static PointF[] GetRotatedRectanglePoints(RectangleF rect, float angle)
        {
            double sin;
            double cos;
            double quadrantAngle = angle % 90.0;
            if (quadrantAngle == 0)
            {
                int quadrant = (int)(angle / 90.0) % 4;
                if (quadrant < 0)
                    quadrant += 4;

                sin = (quadrant == 1) ? 1 : ((quadrant == 3) ? -1 : 0);
                cos = (quadrant == 0) ? 1 : ((quadrant == 2) ? -1 : 0);
            }
            else
            {
                double radians = angle * Math.PI / 180.0;
                sin = Math.Sin(radians);
                cos = Math.Cos(radians);
            }

            PointF center = GetCenterPoint(rect);
            PointF[] rectPoints = GetRectPoints(rect);
            for (int i = 0; i < rectPoints.Length; i++)
            {
                // Subtract in double: there the difference of two floats of comparable magnitude is exact.
                double dx = (double)rectPoints[i].X - center.X;
                double dy = (double)rectPoints[i].Y - center.Y;
                rectPoints[i] = new PointF((float)(center.X + dx * cos - dy * sin), (float)(center.Y + dx * sin + dy * cos));
            }

            return rectPoints;
        }

        /// <summary>
        /// Returns distance between points.
        /// </summary>
        /// <param name="point1">Point 1.</param>
        /// <param name="point2">Point 2.</param>
        public static float GetDistanceBetweenPoints(PointF point1, PointF point2)
        {
            float dX = point1.X - point2.X;
            float dY = point1.Y - point2.Y;
            return (float)Math.Sqrt((float)(dX * dX) + (float)(dY * dY)); // Casting for Java.
        }

        /// <summary>
        /// Value of tolerance that is used in geometric computations.
        /// </summary>
        public const float Tolerance = 0.001f;

        /// <summary>
        /// Returns true if the two sizes are equal within the given tolerance.
        /// </summary>
        public static bool EqualsPaperSize(SizeF size1, SizeF size2, bool isLandscape, double tolerance)
        {
            if (isLandscape)
            {
                if ((Math.Abs(size1.Width - size2.Height) <= tolerance) &&
                    (Math.Abs(size1.Height - size2.Width) <= tolerance))
                    return true;
            }
            else
            {
                if ((Math.Abs(size1.Width - size2.Width) <= tolerance) &&
                    (Math.Abs(size1.Height - size2.Height) <= tolerance))
                    return true;
            }

            return false;
        }
    }
}
