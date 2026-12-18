using HarmonyLib;
using Microsoft.Win32;
using RimWorld;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Verse;

namespace RoofsOnRoofs
{
    ////Harmony Patch for Single Mod
    //
    //[StaticConstructorOnStartup]
    //public static class RoofsOnRoofsHarmonyInit
    //{
    //    static RoofsOnRoofsHarmonyInit()
    //    {
    //        Harmony harmony = new Harmony("RoofsOnRoofs.RoofBuilder");
    //        harmony.PatchAll();
    //    }
    //}

    [DefOf]
    public static class RoofsOnRoofsDefs
    {
        public static DesignationCategoryDef DesignationCategory_Roofs;
    }

    [StaticConstructorOnStartup]
    public static class RoofsOnRoofsTextures
    {
        static Texture2D _roofIcon;
        public static Texture2D RoofIcon
        {
            get
            {
                if (_roofIcon == null)
                {
                    _roofIcon = ContentFinder<Texture2D>.Get("UI/Buttons/ShowRoofGraphicOverlay") ?? TexButton.ShowRoofOverlay;
                }
                return _roofIcon;
            }
        }

        static Texture2D _iconRoofOverlayOn;
        public static Texture2D IconRoofOverlayOn
        {
            get
            {
                if (_iconRoofOverlayOn == null) { _iconRoofOverlayOn = ContentFinder<Texture2D>.Get("UI/Designators/RoofOverlayOn"); }
                return _iconRoofOverlayOn;
            }
        }
        static Texture2D _iconRoofOverlayOff;
        public static Texture2D IconRoofOverlayOff
        {
            get
            {
                if (_iconRoofOverlayOff == null) { _iconRoofOverlayOff = ContentFinder<Texture2D>.Get("UI/Designators/RoofOverlayOff"); }
                return _iconRoofOverlayOff;
            }
        }
    }
}

namespace TinyBuilder
{

	[StaticConstructorOnStartup]
	public static class TinyBuilderHarmonyInit
	{
		static TinyBuilderHarmonyInit()
		{
			Harmony harmony = new Harmony("TinyBuilder.TinyPlace");
			harmony.PatchAll(typeof(TinyBuilderHarmonyInit).Assembly);
		}
	}

	[StaticConstructorOnStartup]
    public static class TinyBuilderTextures
    {
        static Material _LFrameMat;
        public static Material LFrameMat
        {
            get
            {
                if (_LFrameMat == null) _LFrameMat = MaterialPool.MatFrom("UI/Frames/LFrame", ShaderDatabase.Transparent);
                return _LFrameMat;
            }
        }
    }
}

namespace CallToArms
{
    ////Harmony Patch for Single Mod
    //
    //[StaticConstructorOnStartup]
    //public static class CallToArmsHarmonyInit
    //{
    //    static CallToArmsHarmonyInit()
    //    {
    //        Harmony harmony = new Harmony("CallToArms.DraftFunctions");
    //        harmony.PatchAll();
    //    }
    //}

    [DefOf]
    public static class CallToArmsDefs
    {
        public static JobDef DraftAsJob;
    }

	[StaticConstructorOnStartup]
    public static class CallToArmsTextures
    {
        static Texture2D _copyTexture;
        public static Texture2D CopyTexture
        {
            get 
            {
                if(_copyTexture == null) _copyTexture = ContentFinder<Texture2D>.Get("UI/Commands/CopySettings");
                return _copyTexture;
            }
        }
        static Texture2D _pasteTexture;
        public static Texture2D PasteTexture
        {
            get
            {
                if (_pasteTexture == null) _pasteTexture = ContentFinder<Texture2D>.Get("UI/Commands/PasteSettings");
                return _pasteTexture;
            }
        }
    }
}

namespace BamStructure
{
    public class BamStructureSettings : ModSettings
    {
        public string GetUseCategoryIntegrationString() => "BamStructure_UseCategoryIntegration".Translate();
        public string GetUseRoofsOnRoofsString() => "BamStructure_UseRoofsOnRoofs".Translate();
        public string GetUseTinyBuilderString() => "BamStructure_UseTinyBuilder".Translate();
        public string GetUseCallToArmsString() => "BamStructure_UseCallToArms".Translate();
        public string GetUseOwnershipColorForCustomBed() => "BamStructure_UseOwnershipColorForCustomBed".Translate();
        public string GetTrackPawnMovementForRoofVisibilityString() => "RoofsOnRoofs_TrackPawnMovementForRoofVisibility".Translate();
        public string GetTrackThingSelectForRoofVisibilityString() => "RoofsOnRoofs_TrackThingSelectForRoofVisibility".Translate();

		public static bool useCategoryIntegration = false;
		public static bool useRoofsOnRoofs = true;
		public static bool useTinyBuilder = true;
		public static bool useCallToArms = true;

		public static bool trackPawnMovementForRoofVisibility = false;
		public static bool TrackPawnMovementForRoofVisibility => useRoofsOnRoofs && trackPawnMovementForRoofVisibility;

		public static bool trackThingSelectForRoofVisibility = false;
		public static bool TrackThingSelectForRoofVisibility => useRoofsOnRoofs && trackThingSelectForRoofVisibility;

        public override void ExposeData()
        {
            base.ExposeData();

			Scribe_Values.Look(ref useCategoryIntegration, "BamStructureCategoryIntegration", false);
			Scribe_Values.Look(ref useRoofsOnRoofs, "BamStructureUseRoofsOnRoofs", true);
			Scribe_Values.Look(ref useTinyBuilder, "BamStructureUseTinyBuilder", true);
			Scribe_Values.Look(ref useCallToArms, "BamStructureUseCallToArms", true);
			Scribe_Values.Look(ref trackPawnMovementForRoofVisibility, "RoofsOnRoofsTrackPawnMovementForRoofVisibility", false);
			Scribe_Values.Look(ref trackThingSelectForRoofVisibility, "RoofsOnRoofsTrackThingSelectForRoofVisibility", false);
		}

		public void DoWindowContents(Rect inRect)
		{
			var listing = new Listing_Standard();
			listing.Begin(inRect);
			listing.CheckboxLabeled(GetUseCategoryIntegrationString(), ref useCategoryIntegration);
            listing.Label("");
			listing.CheckboxLabeled(GetUseTinyBuilderString(), ref useTinyBuilder);
			//listing.CheckboxLabeled(GetUseCallToArmsString(), ref useCallToArms);
            listing.Label("");
			listing.CheckboxLabeled(GetUseRoofsOnRoofsString(), ref useRoofsOnRoofs);
			listing.CheckboxLabeled(GetTrackPawnMovementForRoofVisibilityString(), ref trackPawnMovementForRoofVisibility);
			listing.CheckboxLabeled(GetTrackThingSelectForRoofVisibilityString(), ref trackThingSelectForRoofVisibility);
			listing.End();
		}
	}

    public class BamStructureMod : Mod
    {
        public static BamStructureSettings Settings;

        public BamStructureMod(ModContentPack content) : base(content)
        {
            Settings = GetSettings<BamStructureSettings>();

			LongEventHandler.ExecuteWhenFinished(() =>
			{
                List<DesignationCategoryDef> RemoveCategories = new List<DesignationCategoryDef>();

                if (!BamStructureSettings.useCategoryIntegration) RemoveCategories.Add(BamStructureDefs.Designation_BamStructure);
                if (!BamStructureSettings.useRoofsOnRoofs) RemoveCategories.Add(BamStructureDefs.DesignationCategory_Roofs);
                if (!BamStructureSettings.useTinyBuilder) RemoveCategories.Add(BamStructureDefs.TinyBuildings);

                if(RemoveCategories.Count > 0)
				{ 
					var removeMethod = typeof(DefDatabase<DesignationCategoryDef>).GetMethod("Remove", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Static);
                    object[] targetArray = new object[1];
                    foreach (DesignationCategoryDef currentCategory in RemoveCategories)
                    {
                        targetArray[0] = currentCategory;
                        if (removeMethod != null) removeMethod?.Invoke(null, targetArray);
                    }
                }
			});
		}
		public override string SettingsCategory() => "BamStructure";
		public override void DoSettingsWindowContents(Rect inRect)
		{
			Settings.DoWindowContents(inRect);
		}
	}


	public class CategoryIntegrator : DefModExtension
	{
		public override void ResolveReferences(Def parentDef)
		{
			base.ResolveReferences(parentDef);

            BuildableDef asBuildable = parentDef as BuildableDef;

            if (asBuildable != null)
            {
                DesignationCategoryDef originCategory = asBuildable.designationCategory;
                if(!BamStructureSettings.useRoofsOnRoofs && originCategory == BamStructureDefs.DesignationCategory_Roofs)
                {
                    asBuildable.designationCategory = null;
                }
                else if(!BamStructureSettings.useTinyBuilder && originCategory == BamStructureDefs.TinyBuildings)
                {
                    asBuildable.designationCategory = null;
                }
                else if (BamStructureSettings.useCategoryIntegration)
                {
                    asBuildable.designationCategory = BamStructureDefs.Designation_BamStructure;
                }
            }

		}
	}
	

	[DefOf]
    public static class BamStructureDefs
    {
        public static JobDef Play_Darts;

        public static ThoughtDef HitBetweenTheEyes;

        public static HediffDef FanBreeze;

        public static FleckDef Fleck_Dart_Red;
        public static FleckDef Fleck_Dart_Yellow;
        public static FleckDef Fleck_Dart_Blue;
        public static FleckDef Fleck_Dart_Green;

		public static DesignationCategoryDef Designation_BamStructure;
		public static DesignationCategoryDef DesignationCategory_Roofs;
		public static DesignationCategoryDef TinyBuildings;
    }

    public class Graphic_Multi_Clamped : Graphic_Multi
    {
        public override void Init(GraphicRequest req)
        {
            base.Init(req);
            MatWest.mainTexture.wrapMode = TextureWrapMode.Clamp;
            MatWest.mainTexture.filterMode = FilterMode.Point;
            MatSouth.mainTexture.wrapMode = TextureWrapMode.Clamp;
            MatSouth.mainTexture.filterMode = FilterMode.Point;
            MatEast.mainTexture.wrapMode = TextureWrapMode.Clamp;
            MatEast.mainTexture.filterMode = FilterMode.Point;
            MatNorth.mainTexture.wrapMode = TextureWrapMode.Clamp;
            MatNorth.mainTexture.filterMode = FilterMode.Point;
        }
    }

    public class Building_CustomBed : Building_Bed
    {
        bool useOwnershipColor = false;
        public bool GetUseOwnershipColor() => useOwnershipColor;

        public override Color DrawColorTwo => GetUseOwnershipColor() ? base.DrawColorTwo : Color.white;

        public override void ExposeData()
        {
            base.ExposeData();
            Scribe_Values.Look(ref useOwnershipColor, "OwnershipColor", false, true);
        }

        public void ToggleOwnershipColor()
        {
            useOwnershipColor = !useOwnershipColor;
            Notify_ColorChanged();
        }
    }
    public class CompProperties_CustomBed : CompProperties { public CompProperties_CustomBed() {compClass = typeof(CompCustomBed);}}

    public class CompCustomBed : ThingComp
    {
        public CompProperties_CustomBed Props => (CompProperties_CustomBed)props;
        public Building_CustomBed Parent => parent as Building_CustomBed;// parent.HasComp<CompCustomBed>() ? (Building_CustomBed)parent : null;
        public bool GetUseOwnershipColor() => Parent?.GetUseOwnershipColor() ?? false;


        public Command_Toggle GetColorToggleButon()
        {
            Command_Toggle result = new Command_Toggle()
            {
                defaultLabel = "BamStructure_Use_Ownership_Color".Translate(),
                icon = ContentFinder<Texture2D>.Get("UI/Commands/Paint_Bed", true),
                groupKey = 4000,
                isActive = GetUseOwnershipColor,
                toggleAction = ToggleOwnershipColor
            };

            return result;
        }

        public void ToggleOwnershipColor()
        {
            Parent?.ToggleOwnershipColor();
        }


        public override IEnumerable<Gizmo> CompGetGizmosExtra()
        {
            if(Parent != null) yield return GetColorToggleButon();
        }
    }

}
