// 共享牌面素材准备：把原厂的扑克牌面与麻将牌复制到统一目录，
// 导入为 Sprite，并打成公共 bundle cardshared.ab（随 MainManifest 启动下载）。
//
// 目的：4 款搬运游戏的 Lua 可按「牌 id」加载对应图片：
//   LoadResource("Cards/3_spade", "cardshared.ab", "Assets/NiuMa/Game/CardShared/", ".png")
//   LoadResource("Tiles/wan1",    "cardshared.ab", "Assets/NiuMa/Game/CardShared/", ".png")
//
// 用法：
//   Unity.exe -quit -batchmode -projectPath <client> \
//     -executeMethod NiuMa.EditorTools.CardArtSetup.Setup -logFile -
using System.Collections.Generic;
using System.Text;
using System.Xml;
using UnityEditor;
using UnityEngine;

namespace NiuMa.EditorTools
{
    public static class CardArtSetup
    {
        public const string BundleName = "cardshared.ab";
        private const string Root = "Assets/NiuMa/Game/CardShared";
        private const string CardSrc = "Assets/NiuMa/Game/GuanDan/Room/Card";
        private const string TileSrc = "Assets/NiuMa/Game/Mahjong/Room/MahjongTiles";
        private const string MainManifest = "Assets/Resources/MainManifest.xml";

        [MenuItem("NiuMa/Setup Shared Card Art")]
        public static void Setup()
        {
            var sb = new StringBuilder();
            EnsureFolder(Root);
            EnsureFolder(Root + "/Cards");
            EnsureFolder(Root + "/Tiles");

            int cards = CopyAll(CardSrc, Root + "/Cards");
            int tiles = CopyAll(TileSrc, Root + "/Tiles", filter: name =>
                System.Text.RegularExpressions.Regex.IsMatch(name, @"^(wan|tiao|tong|zi)\d+$"));

            sb.AppendLine("[CardArt] 复制牌面 " + cards + " 张、麻将牌 " + tiles + " 张");

            int imported = 0, bundled = 0;
            foreach (var dir in new[] { Root + "/Cards", Root + "/Tiles" })
            {
                foreach (var guid in AssetDatabase.FindAssets("t:Texture2D", new[] { dir }))
                {
                    string path = AssetDatabase.GUIDToAssetPath(guid);
                    var imp = AssetImporter.GetAtPath(path) as TextureImporter;
                    if (imp == null) continue;
                    bool changed = false;
                    if (imp.textureType != TextureImporterType.Sprite)
                    {
                        imp.textureType = TextureImporterType.Sprite;
                        imp.spriteImportMode = SpriteImportMode.Single;
                        imp.mipmapEnabled = false;
                        imp.alphaIsTransparency = true;
                        changed = true;
                    }
                    if (imp.assetBundleName != BundleName)
                    {
                        imp.assetBundleName = BundleName;
                        changed = true;
                    }
                    if (changed)
                    {
                        imp.SaveAndReimport();
                        imported++;
                    }
                    if (imp.assetBundleName == BundleName) bundled++;
                }
            }
            sb.AppendLine("[CardArt] 导入/设置 " + imported + " 个，归属 bundle 共 " + bundled + " 个");

            AddToMainManifest(sb);
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Debug.Log(sb.ToString());
        }

        private static void AddToMainManifest(StringBuilder sb)
        {
            var text = System.IO.File.ReadAllText(MainManifest, new System.Text.UTF8Encoding(false));
            if (text.Contains(BundleName))
            {
                sb.AppendLine("[CardArt] MainManifest 已包含 " + BundleName);
                return;
            }
            int idx = text.LastIndexOf("</MainManifest>");
            if (idx < 0)
            {
                sb.AppendLine("[CardArt] MainManifest 结构异常，未插入");
                return;
            }
            string insert = "  <AssetBundle>" + BundleName + "</AssetBundle>\r\n";
            text = text.Insert(idx, insert);
            System.IO.File.WriteAllText(MainManifest, text, new System.Text.UTF8Encoding(false));
            sb.AppendLine("[CardArt] 已把 " + BundleName + " 加入 MainManifest");
        }

        private static int CopyAll(string srcDir, string dstDir,
            System.Func<string, bool> filter = null)
        {
            int n = 0;
            foreach (var guid in AssetDatabase.FindAssets("t:Texture2D", new[] { srcDir }))
            {
                string src = AssetDatabase.GUIDToAssetPath(guid);
                if (!src.EndsWith(".png")) continue;
                string baseName = System.IO.Path.GetFileNameWithoutExtension(src);
                if (filter != null && !filter(baseName)) continue;

                string dst = dstDir + "/" + baseName + ".png";
                if (System.IO.File.Exists(dst)) continue;
                if (!AssetDatabase.CopyAsset(src, dst))
                {
                    Debug.LogWarning("[CardArt] 复制失败: " + src);
                    continue;
                }
                n++;
            }
            return n;
        }

        private static void EnsureFolder(string path)
        {
            if (AssetDatabase.IsValidFolder(path)) return;
            string parent = System.IO.Path.GetDirectoryName(path).Replace('\\', '/');
            string leaf = System.IO.Path.GetFileName(path);
            EnsureFolder(parent);
            AssetDatabase.CreateFolder(parent, leaf);
        }
    }
}
