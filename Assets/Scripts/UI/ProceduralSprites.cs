using System.Collections.Generic;
using UnityEngine;

namespace LastStation
{
    public static class ProceduralSprites
    {
        private static readonly Dictionary<string, Sprite> _cache = new Dictionary<string, Sprite>();

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void OnSubsystemReset()
        {
            var deadKeys = new List<string>();
            foreach (var kv in _cache)
            {
                if (kv.Value == null) deadKeys.Add(kv.Key);
            }
            for (int i = 0; i < deadKeys.Count; i++)
                _cache.Remove(deadKeys[i]);
        }

        private static Sprite GetOrBuild(string key, int w, int h, System.Action<Color[], int, int> paint, float pivotX = 0.5f, float pivotY = 0.5f)
        {
            if (_cache.TryGetValue(key, out var existing) && existing != null)
                return existing;

            var tex = new Texture2D(w, h, TextureFormat.RGBA32, false);
            tex.hideFlags = HideFlags.HideAndDontSave;
            tex.filterMode = FilterMode.Point;
            tex.wrapMode = TextureWrapMode.Clamp;

            var px = new Color[w * h];
            for (int i = 0; i < px.Length; i++) px[i] = Color.clear;

            paint(px, w, h);

            tex.SetPixels(px);
            tex.Apply();

            var sp = Sprite.Create(tex, new Rect(0, 0, w, h), new Vector2(pivotX, pivotY), 16f);
            sp.hideFlags = HideFlags.HideAndDontSave;
            sp.name = $"Proc_{key}";
            _cache[key] = sp;
            return sp;
        }

        private static void SetPx(Color[] px, int w, int h, int x, int y, Color c)
        {
            if (x < 0 || x >= w || y < 0 || y >= h) return;
            if (c.a >= 0.99f)
                px[y * w + x] = c;
            else if (c.a > 0f)
                px[y * w + x] = Color.Lerp(px[y * w + x], new Color(c.r, c.g, c.b, 1f), c.a);
        }

        private static void FillRect(Color[] px, int w, int h, int x0, int y0, int rw, int rh, Color c)
        {
            for (int y = y0; y < y0 + rh; y++)
            {
                for (int x = x0; x < x0 + rw; x++)
                    SetPx(px, w, h, x, y, c);
            }
        }

        private static void DrawLine(Color[] px, int w, int h, int x0, int y0, int x1, int y1, Color c, int thick = 1)
        {
            int dx = Mathf.Abs(x1 - x0), sx = x0 < x1 ? 1 : -1;
            int dy = -Mathf.Abs(y1 - y0), sy = y0 < y1 ? 1 : -1;
            int err = dx + dy;
            while (true)
            {
                FillRect(px, w, h, x0, y0, thick, thick, c);
                if (x0 == x1 && y0 == y1) break;
                int e2 = 2 * err;
                if (e2 >= dy) { err += dy; x0 += sx; }
                if (e2 <= dx) { err += dx; y0 += sy; }
            }
        }

        private static void FillCircle(Color[] px, int w, int h, int cx, int cy, int r, Color c)
        {
            int r2 = r * r;
            for (int y = cy - r; y <= cy + r; y++)
            {
                for (int x = cx - r; x <= cx + r; x++)
                {
                    int d = (x - cx) * (x - cx) + (y - cy) * (y - cy);
                    if (d <= r2) SetPx(px, w, h, x, y, c);
                }
            }
        }

        private static Color Hex(string hex) => UITheme.Hex(hex);

        public static Sprite GetCharacterSprite(SpecialistRole role, bool isCommander, bool isRaider)
        {
            string key = $"Char_{(isRaider ? "Raider" : (isCommander ? "Cmd" : role.ToString()))}";
            return GetOrBuild(key, 16, 24, (px, w, h) =>
            {
                Color skin = Hex("#E2C4A8");
                Color dark = Hex("#0F172A");
                Color boot = Hex("#1E293B");

                if (isRaider)
                {
                    Color coat = Hex("#3F2326");
                    Color hood = Hex("#2B1618");
                    Color goggle = Hex("#EF4444");
                    // Boots & legs
                    FillRect(px, w, h, 4, 0, 3, 6, boot);
                    FillRect(px, w, h, 9, 0, 3, 6, boot);
                    // Coat & spiked shoulder armor
                    FillRect(px, w, h, 3, 6, 10, 9, coat);
                    FillRect(px, w, h, 2, 11, 2, 4, Hex("#57534E"));
                    FillRect(px, w, h, 12, 11, 2, 4, Hex("#57534E"));
                    // Hooded head + red goggles
                    FillRect(px, w, h, 4, 15, 8, 7, hood);
                    FillRect(px, w, h, 5, 17, 2, 2, goggle);
                    FillRect(px, w, h, 9, 17, 2, 2, goggle);
                    // Torch / crowbar
                    FillRect(px, w, h, 13, 8, 2, 10, Hex("#64748B"));
                    FillRect(px, w, h, 13, 18, 2, 2, Hex("#F97316"));
                    return;
                }

                // Legs / Boots
                FillRect(px, w, h, 5, 0, 2, 6, dark);
                FillRect(px, w, h, 9, 0, 2, 6, dark);
                FillRect(px, w, h, 4, 0, 3, 2, boot);
                FillRect(px, w, h, 9, 0, 3, 2, boot);

                Color coatCol = Hex("#475569");
                Color trimCol = Hex("#64748B");
                if (isCommander) { coatCol = Hex("#1E3A5F"); trimCol = Hex("#F59E0B"); }
                else if (role == SpecialistRole.Guard) { coatCol = Hex("#2B4162"); trimCol = Hex("#38BDF8"); }
                else if (role == SpecialistRole.Doctor) { coatCol = Hex("#DCE5EE"); trimCol = Hex("#38BDF8"); }
                else if (role == SpecialistRole.Engineer) { coatCol = Hex("#4A5568"); trimCol = Hex("#F59E0B"); }

                // Torso / Coat
                FillRect(px, w, h, 4, 6, 8, 9, coatCol);
                FillRect(px, w, h, 3, 8, 1, 6, coatCol);
                FillRect(px, w, h, 12, 8, 1, 6, coatCol);
                FillRect(px, w, h, 4, 13, 8, 2, trimCol);

                // Role torso details
                if (isCommander)
                {
                    FillRect(px, w, h, 7, 7, 2, 6, trimCol); // Gold front trim
                }
                else if (role == SpecialistRole.Doctor)
                {
                    FillRect(px, w, h, 10, 9, 2, 4, Hex("#0EA5E9")); // Armband cross
                    SetPx(px, w, h, 11, 11, Color.white);
                }
                else if (role == SpecialistRole.Guard)
                {
                    FillRect(px, w, h, 5, 8, 6, 5, Hex("#1E293B")); // Tactical vest
                    FillRect(px, w, h, 1, 5, 2, 9, Hex("#64748B"));  // Shield / baton
                }
                else if (role == SpecialistRole.Engineer)
                {
                    FillRect(px, w, h, 4, 8, 8, 2, Hex("#B45309")); // Tool belt
                }

                // Head
                FillRect(px, w, h, 5, 15, 6, 5, skin);
                SetPx(px, w, h, 6, 17, dark);
                SetPx(px, w, h, 9, 17, dark);

                // Headgear
                if (isCommander)
                {
                    FillRect(px, w, h, 4, 19, 8, 3, Hex("#0F294A"));
                    FillRect(px, w, h, 4, 19, 9, 1, Hex("#F59E0B")); // Visor brim
                }
                else if (role == SpecialistRole.Guard)
                {
                    FillRect(px, w, h, 4, 18, 8, 4, Hex("#1E293B"));
                    FillRect(px, w, h, 5, 17, 6, 2, Hex("#38BDF8")); // Visor
                }
                else if (role == SpecialistRole.Doctor)
                {
                    FillRect(px, w, h, 5, 20, 6, 2, Hex("#334155")); // Hair
                    FillRect(px, w, h, 5, 15, 6, 2, Hex("#E2E8F0")); // Surgical mask
                }
                else if (role == SpecialistRole.Engineer)
                {
                    FillRect(px, w, h, 4, 19, 8, 3, Hex("#F59E0B")); // Hard hat
                    FillRect(px, w, h, 3, 19, 10, 1, Hex("#D97706"));
                }
                else
                {
                    // Citizen winter hood / beanie
                    FillRect(px, w, h, 4, 19, 8, 3, Hex("#334155"));
                    FillRect(px, w, h, 4, 15, 1, 4, Hex("#334155"));
                    FillRect(px, w, h, 11, 15, 1, 4, Hex("#334155"));
                }
            }, 0.5f, 0f);
        }

        public static Sprite GetFrostedStairsSprite()
        {
            return GetOrBuild("B1_Stairs", 48, 32, (px, w, h) =>
            {
                Color concrete = Hex("#334155");
                Color darkStep = Hex("#1E293B");
                Color frost = Hex("#BAE6FD");
                Color cyanGlow = new Color(0.22f, 0.74f, 0.97f, 0.45f);

                // Cold shaft backlight top-left
                FillRect(px, w, h, 0, 14, 22, 18, cyanGlow);

                // 5 descending concrete steps
                for (int s = 0; s < 5; s++)
                {
                    int sx = s * 9;
                    int sh = 24 - s * 4;
                    FillRect(px, w, h, sx, 0, 10, sh, darkStep);
                    FillRect(px, w, h, sx, sh - 2, 9, 2, concrete);
                    // Frost rim on upper steps
                    if (s < 3)
                        FillRect(px, w, h, sx, sh - 1, 8, 1, frost);
                }
                // Handrail
                DrawLine(px, w, h, 2, 29, 44, 12, Hex("#64748B"), 1);
            });
        }

        public static Sprite GetBlastDoorSprite(int doorLv)
        {
            return GetOrBuild($"B1_Door_{doorLv}", 28, 36, (px, w, h) =>
            {
                Color frame = Hex("#1E293B");
                Color steel = doorLv == 1 ? Hex("#475569") : (doorLv == 2 ? Hex("#64748B") : Hex("#94A3B8"));
                Color slat = Hex("#334155");
                Color amber = Hex("#F59E0B");
                Color dark = Hex("#0F172A");

                // Frame
                FillRect(px, w, h, 2, 0, 24, 34, frame);
                FillRect(px, w, h, 4, 2, 20, 30, steel);

                // Corrugated shutter slats
                for (int y = 6; y < 30; y += 3)
                    FillRect(px, w, h, 4, y, 20, 1, slat);

                // Bottom hazard stripe
                for (int x = 4; x < 24; x += 4)
                {
                    FillRect(px, w, h, x, 2, 2, 3, amber);
                    FillRect(px, w, h, x + 2, 2, 2, 3, dark);
                }

                if (doorLv >= 2)
                {
                    // Cross steel reinforcement beams
                    DrawLine(px, w, h, 5, 6, 22, 28, Hex("#CBD5E1"), 1);
                    DrawLine(px, w, h, 22, 6, 5, 28, Hex("#CBD5E1"), 1);
                }

                if (doorLv >= 3)
                {
                    // Hydraulic pistons + top sentry turret
                    FillRect(px, w, h, 2, 10, 4, 14, amber);
                    FillRect(px, w, h, 22, 10, 4, 14, amber);
                    FillRect(px, w, h, 8, 32, 12, 4, Hex("#1E293B"));
                    FillRect(px, w, h, 3, 33, 6, 2, Hex("#38BDF8")); // Turret barrel pointing outside
                }
            });
        }

        public static Sprite GetScannerGateSprite()
        {
            return GetOrBuild("B1_Scanner", 24, 32, (px, w, h) =>
            {
                Color body = Hex("#334155");
                Color dark = Hex("#1E293B");
                Color cyan = Hex("#38BDF8");

                // Overhead bio-scanner arch
                FillRect(px, w, h, 3, 0, 4, 28, body);
                FillRect(px, w, h, 17, 0, 4, 28, body);
                FillRect(px, w, h, 2, 26, 20, 5, dark);
                FillRect(px, w, h, 5, 28, 14, 2, cyan);
                // Turnstile base + red/cyan bar
                FillRect(px, w, h, 4, 0, 16, 8, dark);
                FillRect(px, w, h, 8, 9, 8, 2, Hex("#CBD5E1"));
                // Vertical scan beam
                FillRect(px, w, h, 11, 10, 2, 16, new Color(0.22f, 0.74f, 0.97f, 0.35f));
            });
        }

        public static Sprite GetStoveSprite()
        {
            return GetOrBuild("B2_Stove", 20, 28, (px, w, h) =>
            {
                Color iron = Hex("#1E293B");
                Color drum = Hex("#334155");
                Color ember = Hex("#F59E0B");
                Color flame = Hex("#FEF08A");

                // Exhaust pipe
                FillRect(px, w, h, 8, 14, 4, 14, iron);
                // Drum body
                FillRect(px, w, h, 4, 2, 12, 13, drum);
                FillRect(px, w, h, 3, 13, 14, 2, iron);
                FillRect(px, w, h, 4, 0, 2, 2, iron);
                FillRect(px, w, h, 14, 0, 2, 2, iron);
                // Glowing grate
                FillRect(px, w, h, 6, 5, 8, 5, ember);
                FillRect(px, w, h, 8, 6, 4, 3, flame);
            });
        }

        public static Sprite GetQuarantinePodSprite(bool occupied, bool sporeConfirmed)
        {
            string key = $"B2_Pod_{(occupied ? (sporeConfirmed ? "Spore" : "Obs") : "Empty")}";
            return GetOrBuild(key, 26, 34, (px, w, h) =>
            {
                Color frame = Hex("#334155");
                Color glass = sporeConfirmed
                    ? new Color(0.64f, 0.90f, 0.21f, 0.22f)
                    : new Color(0.22f, 0.74f, 0.97f, 0.20f);
                Color rim = sporeConfirmed ? Hex("#A3E635") : Hex("#38BDF8");

                // Pod outer frame & HEPA hood
                FillRect(px, w, h, 2, 0, 22, 30, frame);
                FillRect(px, w, h, 4, 3, 18, 22, Hex("#0F172A"));
                FillRect(px, w, h, 4, 3, 18, 22, glass);
                FillRect(px, w, h, 3, 27, 20, 6, Hex("#1E293B"));
                FillRect(px, w, h, 6, 29, 14, 2, rim); // HEPA status light bar

                // Bed cot inside
                FillRect(px, w, h, 5, 4, 16, 3, Hex("#475569"));
                FillRect(px, w, h, 6, 7, 4, 2, Color.white); // Pillow

                if (occupied)
                {
                    // Patient lying on cot
                    FillRect(px, w, h, 6, 8, 4, 4, Hex("#E2C4A8")); // Head
                    FillRect(px, w, h, 10, 7, 10, 4, sporeConfirmed ? Hex("#65A30D") : Hex("#38BDF8")); // Blanket
                }
            });
        }

        public static Sprite GetPumpUnitSprite()
        {
            return GetOrBuild("B3_Pump", 28, 32, (px, w, h) =>
            {
                Color steel = Hex("#334155");
                Color bluePipe = Hex("#1D4ED8");
                Color cyan = Hex("#38BDF8");

                // Vertical sump tank background frame
                FillRect(px, w, h, 2, 0, 12, 28, Hex("#0F172A"));
                FillRect(px, w, h, 2, 27, 12, 2, steel);
                // Motor housing right side
                FillRect(px, w, h, 15, 2, 11, 18, steel);
                FillRect(px, w, h, 17, 14, 7, 4, bluePipe);
                // Discharge pipe up
                FillRect(px, w, h, 19, 20, 4, 12, Hex("#475569"));
                FillRect(px, w, h, 12, 6, 5, 4, cyan);
            });
        }

        public static Sprite GetGeneratorSprite(int plantLv)
        {
            return GetOrBuild($"B3_Gen_{plantLv}", 40, 30, (px, w, h) =>
            {
                Color baseIron = Hex("#1E293B");
                Color block = plantLv == 1 ? Hex("#475569") : (plantLv == 2 ? Hex("#52525B") : Hex("#64748B"));
                Color amber = Hex("#F59E0B");

                // Skid & main engine block
                FillRect(px, w, h, 2, 0, 36, 4, baseIron);
                FillRect(px, w, h, 4, 4, 32, 18, block);
                // Exhaust stack
                FillRect(px, w, h, 28, 22, 4, 8, Hex("#334155"));
                // Cooling fins
                for (int x = 7; x <= 21; x += 3)
                    FillRect(px, w, h, x, 8, 2, 11, baseIron);
                // Control gauge panel
                FillRect(px, w, h, 24, 7, 10, 10, baseIron);
                FillRect(px, w, h, 26, 12, 6, 3, amber);
                if (plantLv >= 2)
                    FillRect(px, w, h, 6, 22, 18, 4, Hex("#38BDF8")); // Secondary turbo manifold
                if (plantLv >= 3)
                    FillRect(px, w, h, 2, 22, 4, 6, amber);
            });
        }

        public static Sprite GetFanHousingSprite()
        {
            return GetOrBuild("B3_FanHousing", 32, 32, (px, w, h) =>
            {
                FillCircle(px, w, h, 16, 16, 15, Hex("#1E293B"));
                FillCircle(px, w, h, 16, 16, 13, Hex("#0F172A"));
            });
        }

        public static Sprite GetFanRotorSprite()
        {
            return GetOrBuild("B3_FanRotor", 28, 28, (px, w, h) =>
            {
                Color blade = Hex("#94A3B8");
                Color hub = Hex("#A3E635");
                // 4 radial blades
                FillRect(px, w, h, 12, 2, 4, 24, blade);
                FillRect(px, w, h, 2, 12, 24, 4, blade);
                FillCircle(px, w, h, 14, 14, 3, hub);
            });
        }

        public static Sprite GetRailTrackSprite()
        {
            return GetOrBuild("B4_Track", 96, 12, (px, w, h) =>
            {
                Color ballast = Hex("#1E293B");
                Color tie = Hex("#334155");
                Color rail = Hex("#94A3B8");

                FillRect(px, w, h, 0, 0, w, 5, ballast);
                for (int x = 2; x < w; x += 8)
                    FillRect(px, w, h, x, 2, 4, 4, tie);
                FillRect(px, w, h, 0, 5, w, 2, rail);
            });
        }

        public static Sprite GetMotorcarSprite(int lv)
        {
            return GetOrBuild($"B4_Motorcar_{lv}", 64, 28, (px, w, h) =>
            {
                Color wheel = Hex("#1E293B");
                Color chassis = Hex("#334155");
                Color body = lv == 1 ? Hex("#64748B") : (lv == 2 ? Hex("#475569") : Hex("#996CAC"));
                Color cab = Hex("#38BDF8");
                Color ram = Hex("#F59E0B");

                // 4 steel wheels
                FillCircle(px, w, h, 12, 4, 3, wheel);
                FillCircle(px, w, h, 20, 4, 3, wheel);
                FillCircle(px, w, h, 42, 4, 3, wheel);
                FillCircle(px, w, h, 50, 4, 3, wheel);

                // Heavy underframe
                FillRect(px, w, h, 6, 5, 50, 4, chassis);

                // Main cabin
                int cabW = lv == 1 ? 26 : (lv == 2 ? 36 : 44);
                int cabX = lv == 1 ? 18 : 10;
                FillRect(px, w, h, cabX, 9, cabW, 11, body);
                // Windows
                FillRect(px, w, h, cabX + cabW - 8, 13, 6, 5, cab);
                if (lv >= 2) FillRect(px, w, h, cabX + 6, 13, 8, 4, cab);
                if (lv >= 3)
                {
                    // Front hydraulic breach ram + amber hazard bar
                    FillRect(px, w, h, 54, 7, 8, 9, ram);
                    FillRect(px, w, h, 52, 9, 4, 11, Hex("#CBD5E1"));
                }
                // Headlight
                FillRect(px, w, h, cabX + cabW - 1, 10, 2, 3, Hex("#FEF08A"));
            });
        }

        public static Sprite GetModuleOverlaySprite(MotorcarModule mod)
        {
            return GetOrBuild($"B4_Mod_{mod}", 64, 28, (px, w, h) =>
            {
                if (mod == MotorcarModule.SteelArmor)
                {
                    // Riveted sloped armor plates along front & lower flank
                    FillRect(px, w, h, 12, 9, 38, 4, Hex("#94A3B8"));
                    FillRect(px, w, h, 48, 8, 6, 10, Hex("#CBD5E1"));
                }
                else if (mod == MotorcarModule.DrainPump)
                {
                    // Side blue pump cylinder + intake pipe
                    FillRect(px, w, h, 12, 9, 10, 7, Hex("#1D4ED8"));
                    FillRect(px, w, h, 14, 16, 4, 5, Hex("#38BDF8"));
                }
                else if (mod == MotorcarModule.CargoBay)
                {
                    // Amber rear cargo container
                    FillRect(px, w, h, 4, 9, 14, 12, Hex("#D97706"));
                    FillRect(px, w, h, 6, 17, 10, 2, Hex("#F59E0B"));
                }
                else if (mod == MotorcarModule.UvcTurret)
                {
                    // Roof UV-C emitter turret
                    FillRect(px, w, h, 28, 20, 8, 5, Hex("#1E293B"));
                    FillRect(px, w, h, 35, 22, 7, 2, Hex("#A3E635"));
                    FillRect(px, w, h, 30, 25, 4, 2, Hex("#38BDF8"));
                }
            });
        }

        public static Sprite GetTunnelArchSprite()
        {
            return GetOrBuild("B4_Tunnel", 36, 32, (px, w, h) =>
            {
                Color concrete = Hex("#334155");
                Color dark = Hex("#070A0F");
                FillRect(px, w, h, 0, 0, w, h, concrete);
                FillCircle(px, w, h, 18, 14, 13, dark);
                FillRect(px, w, h, 5, 0, 26, 14, dark);
                // Arch rim
                FillRect(px, w, h, 2, 0, 3, 20, Hex("#475569"));
                FillRect(px, w, h, 31, 0, 3, 20, Hex("#475569"));
            });
        }

        public static Sprite GetCctvScanlineSprite()
        {
            return GetOrBuild("CCTV_Scanlines", 8, 32, (px, w, h) =>
            {
                for (int y = 0; y < h; y++)
                {
                    if (y % 2 == 0)
                    {
                        for (int x = 0; x < w; x++)
                            SetPx(px, w, h, x, y, new Color(0f, 0f, 0f, 0.25f));
                    }
                }
            });
        }
    }
}
