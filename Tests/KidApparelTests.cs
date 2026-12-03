using DevTools.Testing;
using RimWorld;
using Verse;

namespace VAEKidScarfAndGloves.Tests
{
    [TestFixture(TestType.Playing)]
    public class KidApparelTests
    {
        private Pawn pawn;

        private static ThingDef Def(string defName)
        {
            var def = DefDatabase<ThingDef>.GetNamedSilentFail(defName);
            Expect.IsNotNull(def, $"{defName} should exist in Vanilla Apparel Expanded");
            return def;
        }

        private Pawn Generate(DevelopmentalStage stage)
        {
            pawn = PawnGenerator.GeneratePawn(new PawnGenerationRequest(PawnKindDefOf.Colonist, Faction.OfPlayer,
                forceGenerateNewPawn: true, developmentalStages: stage));
            Expect.AreEqual(stage, pawn.DevelopmentalStage, "the generated pawn should have the requested stage");
            return pawn;
        }

        [Test]
        [TestCase("VAE_Headgear_Scarf")]
        [TestCase("VAE_Handwear_Gloves")]
        [TestCase("VAE_Footwear_Shoes")]
        [TestCase("VAE_Footwear_Boots")]
        public void ChildCanWear(string defName)
        {
            var def = Def(defName);
            var child = Generate(DevelopmentalStage.Child);
            Expect.IsTrue(def.apparel.PawnCanWear(child), $"a child should be able to wear {defName}");
            Expect.IsTrue(ApparelUtility.HasPartsToWear(child, def), $"a child should have the body parts for {defName}");
        }

        // Guard: passes with and without the mod.
        [Test]
        [TestCase("VAE_Headgear_Scarf")]
        [TestCase("VAE_Handwear_Gloves")]
        [TestCase("VAE_Footwear_Shoes")]
        [TestCase("VAE_Footwear_Boots")]
        public void AdultCanButBabyCannotWear(string defName)
        {
            var apparel = Def(defName).apparel;
            Expect.IsTrue(apparel.PawnCanWear(Gender.None, DevelopmentalStage.Adult), $"adults should still wear {defName}");
            Expect.IsFalse(apparel.PawnCanWear(Gender.None, DevelopmentalStage.Baby), $"babies should not wear {defName}");
        }

        // Guard: if one of these gets a worn graphic, children need a "_Child" texture for it.
        [Test]
        [TestCase("VAE_Handwear_Gloves")]
        [TestCase("VAE_Footwear_Shoes")]
        [TestCase("VAE_Footwear_Boots")]
        public void IsNotDrawnOnPawns(string defName)
        {
            var apparel = Def(defName).apparel;
            Expect.IsTrue(apparel.wornGraphicPath.NullOrEmpty() && apparel.wornGraphicPaths.NullOrEmpty()
                && !apparel.HasDefinedGraphicProperties, $"{defName} should have no worn graphic");
        }

        // Guard: Overhead + ApparelHead is what makes the game scale the scarf with the child's head.
        [Test]
        public void ScarfIsDrawnOnTheHead()
        {
            var apparel = Def("VAE_Headgear_Scarf").apparel;
            Expect.AreEqual(ApparelLayerDefOf.Overhead, apparel.LastLayer, "the scarf should be on the Overhead layer");
            Expect.AreEqual(PawnRenderNodeTagDefOf.ApparelHead, apparel.parentTagDef, "the scarf should attach to the head");
        }

        [TearDown]
        public void TearDown()
        {
            if (pawn != null && !pawn.Destroyed)
            {
                pawn.Destroy();
            }
            pawn = null;
        }
    }
}
