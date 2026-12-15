using DevelopersQuest.Core.Stats;
using DevelopersQuest.Rendering.Geometry;
using CharacterAttribute = DevelopersQuest.Core.Characters.AttributeType;

/// <summary>
/// Fixed points on the body where gear attaches. Real-world units: 1 unit = 1 metre.
/// The character faces -Z, so their right hand is on -X (the viewer's left).
/// </summary>
public static class PlayerRig
{
    public const double Height = 1.80;

    public static readonly Vector3 HeadCentre = new(0, 1.68, 0);
    public const double HeadHalfWidth = 0.085;
    public const double HeadHalfHeight = 0.11;
    public const double HeadHalfDepth = 0.10;

    public static readonly Vector3 RightHand = new(-0.37, 0.80, -0.02);
    public static readonly Vector3 LeftHand = new(0.37, 0.80, -0.02);
}

public static class PlayerModelFactory
{
    /// <summary>How strongly each attribute shapes the body, each 0..1.</summary>
    public readonly record struct PlayerBodyShape(double Strength, double Constitution, double Dexterity)
    {
        /// <summary>The 0..1 value where the body looks exactly as it does now (about 21 points).</summary>
        public const double Reference = 0.45;

        public static readonly PlayerBodyShape Default = new(Reference, Reference, Reference);

        public static PlayerBodyShape FromAttributes(IReadOnlyDictionary<CharacterAttribute, double> attributes) => new(
            Curve(attributes[CharacterAttribute.Strength]),
            Curve(attributes[CharacterAttribute.Constitution]),
            Curve(attributes[CharacterAttribute.Dexterity]));

        // 1..100 -> 0..1, rising quickly at first so the first few points are visible.
        private static double Curve(double value) =>
            Math.Sqrt(Math.Clamp((value - CharacterAttributes.BaseValue) / (CharacterAttributes.MaxValue - CharacterAttributes.BaseValue), 0, 1));

        // 0 -> 0.775, Reference -> 1.0, 1 -> 1.275. Raise the 0.5 for more dramatic bodies.
        private static double Scale(double t) => 1 + (t - Reference) * 0.5;

        public double StrengthScale => Scale(Strength);
        public double ConstitutionScale => Scale(Constitution);
        public double DexterityScale => Scale(Dexterity);
    }
    public static Mesh CreatePlayerBody() => CreatePlayerBody(PlayerBodyShape.Default);

    public static Mesh CreatePlayerBody(PlayerBodyShape shape)
    {
        var b = new MeshBuilder();

        // Smooth ellipsoid, used for the head, joints and hands.
        void Ellipsoid(Vector3 c, double rx, double ry, double rz, int lat = 8, int lon = 12)
        {
            int top = b.AddVertex(new(c.X, c.Y + ry, c.Z));
            int bottom = b.AddVertex(new(c.X, c.Y - ry, c.Z));
            int[] rings = new int[lat - 1];

            for (int j = 1; j < lat; j++)
            {
                double phi = Math.PI * j / lat;
                double y = c.Y + ry * Math.Cos(phi);
                double s = Math.Sin(phi);
                int start = -1;

                for (int i = 0; i < lon; i++)
                {
                    double a = 2 * Math.PI * i / lon;
                    int index = b.AddVertex(new(c.X + Math.Cos(a) * rx * s, y, c.Z + Math.Sin(a) * rz * s));
                    if (i == 0) start = index;
                }

                rings[j - 1] = start;
            }

            for (int i = 0; i < lon; i++)
            {
                int next = (i + 1) % lon;

                b.AddTriangle(top, rings[0] + i, rings[0] + next, Material.Skin, c);
                b.AddTriangle(bottom, rings[^1] + i, rings[^1] + next, Material.Skin, c);

                for (int j = 0; j < rings.Length - 1; j++)
                    b.AddQuad(rings[j] + i, rings[j] + next, rings[j + 1] + next, rings[j + 1] + i, Material.Skin, c);
            }
        }

        // Tapered tube between two points: arms, legs, neck.
        void Limb(Vector3 a, Vector3 c, double ra, double rc, int sides = 8)
        {
            Vector3 d = c.Minus(a).Normalized();
            Vector3 helper = Math.Abs(d.Z) < 0.9 ? new(0, 0, 1) : new(1, 0, 0);
            Vector3 u = d.Cross(helper).Normalized();
            Vector3 v = d.Cross(u).Normalized();
            Vector3 mid = new((a.X + c.X) / 2, (a.Y + c.Y) / 2, (a.Z + c.Z) / 2);

            int Ring(Vector3 centre, double r)
            {
                int start = -1;
                for (int i = 0; i < sides; i++)
                {
                    double ang = 2 * Math.PI * i / sides;
                    double cs = Math.Cos(ang) * r, sn = Math.Sin(ang) * r;
                    int index = b.AddVertex(new(
                        centre.X + u.X * cs + v.X * sn,
                        centre.Y + u.Y * cs + v.Y * sn,
                        centre.Z + u.Z * cs + v.Z * sn));
                    if (i == 0) start = index;
                }
                return start;
            }

            int lo = Ring(a, ra), hi = Ring(c, rc);
            int capA = b.AddVertex(a), capC = b.AddVertex(c);

            for (int i = 0; i < sides; i++)
            {
                int next = (i + 1) % sides;
                b.AddQuad(lo + i, lo + next, hi + next, hi + i, Material.Skin, mid);
                b.AddTriangle(capA, lo + i, lo + next, Material.Skin, mid);
                b.AddTriangle(capC, hi + i, hi + next, Material.Skin, mid);
            }
        }

        // Torso: a stack of elliptical rings from the pelvis up to the base of the neck.
        // Multipliers. 1.0 is the current default build.
        double str = shape.StrengthScale, con = shape.ConstitutionScale, dex = shape.DexterityScale;

        double shoulders = str;                       // shoulder and chest width, and how far the arms hang out
        double chestDepth = 1 + (str - 1) * 0.5;      // chest depth
        double arms = str * (1 - (dex - 1) * 0.25);   // arm thickness (Dexterity slims it a little)
        double legs = con * (1 - (dex - 1) * 0.25);   // thigh and calf thickness
        double neck = con;
        double trunk = 1 + (con - 1) * 0.6;           // torso depth below the chest
        double hips = 1 + (con - 1) * 0.8;            // pelvis and hip width
        double waist = 1 - (dex - 1) * 0.5;           // waist width: narrower with more Dexterity
        double legLift = (dex - 1) * 0.10;            // longer legs with Dexterity, taken from the torso

        // Torso: (y, half-width, half-depth, centre z)
        (double Y, double Rx, double Rz, double Cz)[] torso =
        [
            (0.84 + legLift, 0.18 * hips, 0.11 * trunk, 0.00),     // pelvis
    (0.93 + legLift, 0.20 * hips, 0.12 * trunk, 0.00),     // hips
    (1.07 + legLift, 0.18 * waist, 0.115 * trunk, 0.00),   // waist
    (1.20, 0.23 * shoulders, 0.14 * chestDepth, -0.01),    // lower chest
    (1.32, 0.27 * shoulders, 0.15 * chestDepth, -0.015),   // chest
    (1.42, 0.29 * shoulders, 0.13 * chestDepth, 0.00),     // shoulders
    (1.48, 0.20 * (1 + (shoulders - 1) * 0.7), 0.10, 0.00),// traps
    (1.52, 0.09 * neck, 0.08 * neck, 0.00)                 // base of the neck
        ];

        const int lon = 12;
        int[] torsoRings = torso.Select(p =>
        {
            int start = -1;
            for (int i = 0; i < lon; i++)
            {
                double a = 2 * Math.PI * i / lon;
                int index = b.AddVertex(new(Math.Cos(a) * p.Rx, p.Y, p.Cz + Math.Sin(a) * p.Rz));
                if (i == 0) start = index;
            }
            return start;
        }).ToArray();

        for (int r = 0; r < torso.Length - 1; r++)
        {
            Vector3 inside = new(0, (torso[r].Y + torso[r + 1].Y) / 2, (torso[r].Cz + torso[r + 1].Cz) / 2);

            for (int i = 0; i < lon; i++)
            {
                int next = (i + 1) % lon;
                b.AddQuad(torsoRings[r] + i, torsoRings[r] + next, torsoRings[r + 1] + next, torsoRings[r + 1] + i,
                          Material.Skin, inside);
            }
        }

        int torsoBottom = b.AddVertex(new(0, torso[0].Y, torso[0].Cz));
        int torsoTop = b.AddVertex(new(0, torso[^1].Y, torso[^1].Cz));
        for (int i = 0; i < lon; i++)
        {
            int next = (i + 1) % lon;
            b.AddTriangle(torsoBottom, torsoRings[0] + i, torsoRings[0] + next, Material.Skin, new(0, 1.1, 0));
            b.AddTriangle(torsoTop, torsoRings[^1] + i, torsoRings[^1] + next, Material.Skin, new(0, 1.3, 0));
        }

        // Neck and head
        Limb(new(0, 1.50, 0), new(0, 1.60, -0.005), 0.075 * neck, 0.065 * neck);
        Ellipsoid(PlayerRig.HeadCentre, PlayerRig.HeadHalfWidth, PlayerRig.HeadHalfHeight, PlayerRig.HeadHalfDepth, lat: 10, lon: 14);

        double legX = 0.01 + 0.115 * legs;          // 0.125 at the default; spreads as the thighs thicken
        double hipY = 0.90 + legLift;
        double kneeY = 0.48 + legLift * 0.5;
        double foot = 1 + (legs - 1) * 0.5;

        foreach (int side in new[] { -1, 1 })
        {
            // Arm: shoulder -> elbow -> wrist -> hand
            Ellipsoid(new(side * 0.30 * shoulders, 1.39, 0), 0.075 * arms, 0.075 * arms, 0.075 * arms, lat: 6, lon: 8);
            Limb(new(side * 0.30 * shoulders, 1.39, 0), new(side * 0.34 * shoulders, 1.14, 0), 0.07 * arms, 0.058 * arms);
            Ellipsoid(new(side * 0.34 * shoulders, 1.14, 0), 0.055 * arms, 0.055 * arms, 0.055 * arms, lat: 6, lon: 8);
            Limb(new(side * 0.34 * shoulders, 1.14, 0), new(side * 0.37 * shoulders, 0.88, -0.02), 0.058 * arms, 0.04 * arms);
            Ellipsoid(new(side * 0.37 * shoulders, 0.80, -0.02), 0.038 * arms, 0.065, 0.045 * arms, lat: 6, lon: 8);

            // Leg: hip -> knee -> ankle -> foot
            Ellipsoid(new(side * legX, hipY, 0), 0.115 * legs, 0.115 * legs, 0.115 * legs, lat: 6, lon: 8);
            Limb(new(side * legX, hipY, 0), new(side * legX, kneeY, -0.01), 0.115 * legs, 0.085 * legs);
            Ellipsoid(new(side * legX, kneeY, -0.01), 0.078 * legs, 0.078 * legs, 0.078 * legs, lat: 6, lon: 8);
            Limb(new(side * legX, kneeY, -0.01), new(side * legX, 0.08, 0), 0.085 * legs, 0.045 * legs);
            b.AddBox(new(side * legX, 0.04, -0.05), new(0.05 * foot, 0.04, 0.10), Material.Skin, Material.Skin);
        }

        {
            // Barbarian kilt: a heavy belt with short leather tails front and back,
            // each tail trimmed with fur and cut to a point at a different length.

            // Torso size at any height, interpolated between the rings so the belt follows the build.
            (double Rx, double Rz, double Cz) TorsoAt(double y)
            {
                for (int r = 0; r < torso.Length - 1; r++)
                {
                    if (y > torso[r + 1].Y) continue;

                    double t = Math.Clamp((y - torso[r].Y) / (torso[r + 1].Y - torso[r].Y), 0, 1);
                    return (torso[r].Rx + (torso[r + 1].Rx - torso[r].Rx) * t,
                            torso[r].Rz + (torso[r + 1].Rz - torso[r].Rz) * t,
                            torso[r].Cz + (torso[r + 1].Cz - torso[r].Cz) * t);
                }

                return (torso[^1].Rx, torso[^1].Rz, torso[^1].Cz);
            }

            // Thigh size and position at any height, so the tails hang clear of the legs.
            double ThighRadius(double y) => legs * (0.115 - 0.03 * Math.Clamp((hipY - y) / (hipY - kneeY), 0, 1));
            double ThighCentreZ(double y) => -0.01 * Math.Clamp((hipY - y) / (hipY - kneeY), 0, 1);

            // Belt: wide and thick
            const double beltOffset = 0.024;
            double beltLow = 0.92 + legLift, beltHigh = 1.03 + legLift;

            int BeltRing(double y)
            {
                var t = TorsoAt(y);
                int start = -1;
                for (int i = 0; i < lon; i++)
                {
                    double ang = 2 * Math.PI * i / lon;
                    int index = b.AddVertex(new(Math.Cos(ang) * (t.Rx + beltOffset), y, t.Cz + Math.Sin(ang) * (t.Rz + beltOffset)));
                    if (i == 0) start = index;
                }
                return start;
            }

            int lowRing = BeltRing(beltLow), highRing = BeltRing(beltHigh);
            Vector3 beltInside = new(0, (beltLow + beltHigh) / 2, 0);

            for (int i = 0; i < lon; i++)
            {
                int next = (i + 1) % lon;
                b.AddQuad(lowRing + i, lowRing + next, highRing + next, highRing + i, Material.LeatherDark, beltInside);
            }

            // Heavy buckle plate on the front, with a dark centre
            double beltMid = (beltLow + beltHigh) / 2;
            var beltTorso = TorsoAt(beltMid);
            double buckleZ = beltTorso.Cz - (beltTorso.Rz + beltOffset);
            b.AddBox(new(0, beltMid, buckleZ - 0.006), new(0.05, 0.042, 0.012), Material.Brass, Material.Brass);
            b.AddBox(new(0, beltMid, buckleZ - 0.016), new(0.022, 0.02, 0.006), Material.LeatherDark, Material.LeatherDark);

            // Tails
            const double clearance = 0.02;                     // gap between a tail and the thigh
            double flapTop = beltLow + 0.025;                  // tucked up under the belt
            double flapBottom = 0.70 + legLift * 0.7;          // lowest hem point
            double flapHalfWidth = TorsoAt(flapTop).Rx * 0.8;

            // Where a point on a tail sits: hugging the body under the belt, then swinging out to hang in front of the thigh.
            Vector3 FlapPoint(int dir, double x, double y, double puff)
            {
                var t = TorsoAt(y);
                double ratio = Math.Min(Math.Abs(x) / t.Rx, 0.99);
                double zBelt = t.Cz + dir * (t.Rz * Math.Sqrt(1 - ratio * ratio) + 0.004);
                double zHang = ThighCentreZ(y) + dir * (ThighRadius(y) + clearance);
                double hang = Math.Clamp((flapTop - y) / 0.14, 0, 1);

                return new(x, y, zBelt + (zHang - zBelt) * hang + dir * puff);
            }

            void Tail(int dir, double xLeft, double xRight, double length)
            {
                double yEnd = flapTop - (flapTop - flapBottom) * length;
                double yFur = yEnd + 0.05;
                double xMid = (xLeft + xRight) / 2;

                // Leather part, two rows from the belt down to the fur
                double[] rowY = [flapTop, (flapTop + yFur) / 2, yFur];
                int[] left = rowY.Select(yy => b.AddVertex(FlapPoint(dir, xLeft, yy, 0))).ToArray();
                int[] right = rowY.Select(yy => b.AddVertex(FlapPoint(dir, xRight, yy, 0))).ToArray();

                for (int r = 0; r < 2; r++)
                {
                    double yMid = (rowY[r] + rowY[r + 1]) / 2;
                    b.AddQuad(left[r], right[r], right[r + 1], left[r + 1], Material.Leather, new(0, yMid, 0));
                    b.AddQuad(left[r], right[r], right[r + 1], left[r + 1], Material.LeatherDark, new(0, yMid, dir));
                }

                // Fur band, puffed slightly outwards, ending in a point
                int furLeft = b.AddVertex(FlapPoint(dir, xLeft, yEnd + 0.03, 0.014));
                int furRight = b.AddVertex(FlapPoint(dir, xRight, yEnd + 0.03, 0.014));
                int tip = b.AddVertex(FlapPoint(dir, xMid, yEnd, 0.014));
                double furMid = yEnd + 0.04;

                b.AddQuad(left[2], right[2], furRight, furLeft, Material.Cork, new(0, furMid, 0));
                b.AddQuad(left[2], right[2], furRight, furLeft, Material.LeatherDark, new(0, furMid, dir));
                b.AddTriangle(furLeft, furRight, tip, Material.Cork, new(0, furMid, 0));
                b.AddTriangle(furLeft, furRight, tip, Material.LeatherDark, new(0, furMid, dir));
            }

            // dir: -1 = front (-Z), +1 = back (+Z). One length per tail, as a fraction of the full length.
            void Flap(int dir, double[] lengths)
            {
                double cell = 2 * flapHalfWidth / lengths.Length;

                for (int i = 0; i < lengths.Length; i++)
                {
                    double x0 = -flapHalfWidth + i * cell + cell * 0.06;
                    double x1 = -flapHalfWidth + (i + 1) * cell - cell * 0.06;
                    Tail(dir, x0, x1, lengths[i]);
                }
            }

            Flap(-1, [0.85, 1.00, 0.70, 1.00, 0.90]);   // front
            Flap(1, [0.90, 0.75, 1.00, 0.80, 1.00]);    // back
        }

        return b.BuildAsIs();
    }
}