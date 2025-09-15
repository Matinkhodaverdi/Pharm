using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Pharm.Models.Models;
using Pharm.Models.Models.Category;
using Pharm.Models.Models.ShoppingCart;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TypeCategory = Pharm.Models.Models.Category.TypeCategory;

namespace Pharm.DataAccess.Data
{
    public class ApplicationDbContext : IdentityDbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {

        }

        #region Product

        public DbSet<Brand> Brands { get; set; }
        public DbSet<ScaleCategory> ScaleCategories { get; set; }
        public DbSet<Scale> Scales { get; set; }
        public DbSet<ThermometerCategory> ThermometerCategories { get; set; }
        public DbSet<Thermometer> Thermometers { get; set; }
        public DbSet<MassageCategory> MassageCategories { get; set; }
        public DbSet<Massage> Massages { get; set; }
        public DbSet<PressureCategory> PressureCategories { get; set; }
        public DbSet<Pressure> Pressures { get; set; }
        public DbSet<WheelchairCategory> WheelchairCategories { get; set; }
        public DbSet<Wheelchair> Wheelchairs { get; set; }
        public DbSet<BloodSugarCategory> BloodSugarCategories { get; set; }
        public DbSet<BloodSugar> BloodSugars { get; set; }
        public DbSet<OptometryCategory> OptometryCategories { get; set; }
        public DbSet<Optometry> Optometries { get; set; }
        public DbSet<FumigationCategory> FumigationCategories { get; set; }
        public DbSet<Fumigation> Fumigations { get; set; }
        public DbSet<OxygenGeneratorCategory> oxygenGeneratorCategories { get; set; }
        public DbSet<OxygenGenerator> OxygenGenerators { get; set; }
        public DbSet<PurificationCategory> PurificationCategories { get; set; }
        public DbSet<Purification> Purifications { get; set; }
        public DbSet<LiftCategory> LiftCategories { get; set; }
        public DbSet<Lift> Lifts { get; set; }
        public DbSet<PhysiotherapyCategory> PhysiotherapyCategories { get; set; }
        public DbSet<Physiotherapy> Physiotherapies { get; set; }
        public DbSet<BedCategory> BedCategories { get; set; }
        public DbSet<Bed> Beds { get; set; }
        public DbSet<TioletCategory> TioletCategories { get; set; }
        public DbSet<Tiolet> Tiolets { get; set; }
        public DbSet<TrolleyCategory> TrolleyCategories { get; set; }
        public DbSet<Trolley> Trolleys { get; set; }
        public DbSet<ModelCategory> ModelCategories { get; set; }
        public DbSet<SizeCategory> SizeCategories { get; set; }
        public DbSet<ProsthesisCategory> ProsthesisCategories { get; set; }
        public DbSet<Prosthesis> Prostheses { get; set; }
        public DbSet<MicroneedlingPen> MicroneedlingPens { get; set; }
        public DbSet<SlimmingBeltCategory> SlimmingBeltCategories { get; set; }
        public DbSet<SlimmingBelt> SlimmingBelts { get; set; }
        public DbSet<GenSurgery> GenSurgeries { get; set; }
        public DbSet<SurgicalBraCategory> SurgicalBraCategories { get; set; }
        public DbSet<SurgicalBra> SurgicalBras { get; set; }
        public DbSet<AroundTheChest> AroundTheChests { get; set; }
        public DbSet<Color> Colors { get; set; }
        public DbSet<SutureThread> SutureThreads { get; set; }
        public DbSet<OstomyPasteCategory> OstomyPasteCategories { get; set; }
        public DbSet<OstomyPaste> OstomyPastes { get; set; }
        public DbSet<UrostomBagCategory> UrostomBagCategories { get; set; }
        public DbSet<UrostomBagSize> UrostomBagSizes { get; set; }
        public DbSet<UrostomBag> UrostomBags { get; set; }
        public DbSet<OstomyPowderSize> OstomyPowderSizes { get; set; }
        public DbSet<OstomyPowder> OstomyPowders { get; set; }
        public DbSet<GlovesSize> GlovesSizes { get; set; }
        public DbSet<Glove> Gloves { get; set; }
        public DbSet<LatexCategory> LatexCategories { get; set; }
        public DbSet<Latex> Latexes { get; set; }
        public DbSet<Nitrile> Nitriles { get; set; }
        public DbSet<CountryCategory> CountryCategories { get; set; }
        public DbSet<HandSanitizer> HandSanitizers { get; set; }
        public DbSet<TypeCategory> TypeCategories { get; set; }
        public DbSet<Surface> Surfaces { get; set; }
        public DbSet<MedicalInstrument> MedicalInstruments { get; set; }
        public DbSet<PaperChannel> PaperChannels { get; set; }
        public DbSet<PaperDimension> PaperDimensions { get; set; }
        public DbSet<ECGPaper> ECGPapers { get; set; }
        public DbSet<AbslangType> AbslangTypes { get; set; }
        public DbSet<Abslang> Abslangs { get; set; }
        public DbSet<NumberCategory> NumberCategories { get; set; }
        public DbSet<WashingSet> WashingSets { get; set; }
        public DbSet<NasalTampon> NasalTampons { get; set; }
        public DbSet<EpiduralNeedleSize> EpiduralNeedleSizes { get; set; }
        public DbSet<EpiduralNeedle> EpiduralNeedles { get; set; }
        public DbSet<AcupunctureNeedle> AcupunctureNeedles { get; set; }
        public DbSet<DressingGauze> DressingGauzes { get; set; }
        public DbSet<PatientMattress> PatientMattreses { get; set; }
        public DbSet<MollageCategory> MollageCategories { get; set; }
        public DbSet<EyeMollage> EyeMollages { get; set; }
        public DbSet<MuscleMollage> MuscleMollages { get; set; }
        public DbSet<MollageBreathing> MollageBreathings { get; set; }
        public DbSet<DentalMollage> DentalMollages { get; set; }
        public DbSet<ShoppingCartScale> ShoppingCartScales { get; set; }
        public DbSet<Role> Roles { get; set; }
        public DbSet<ApplicationUser> ApplicationUsers { get; set; }


        #endregion


        #region ShoppingCartProduct

        public DbSet<ShoppingCartPressure> ShoppingCartPressures { get; set; }
        public DbSet<ShoppingCartThermometer> ShoppingCartThermometers { get; set; }
        public DbSet<ShoppingCartBloodSugar> ShoppingCartBloodSugars { get; set; }
        public DbSet<ShoppingCartOptometry> ShoppingCartOptometries { get; set; }
        public DbSet<ShoppingCartOxygenGenerator> ShoppingCartOxygenGenerators { get; set; }
        public DbSet<ShoppingCartFumigation> ShoppingCartFumigations { get; set; }
        public DbSet<ShoppingCartPurification> ShoppingCartPurifications { get; set; }
        public DbSet<ShoppingCartWheelchair> ShoppingCartWheelchairs { get; set; }
        public DbSet<ShoppingCartPhysiotherapy> ShoppingCartPhysiotherapies { get; set; }
        public DbSet<ShoppingCartTiolet> ShoppingCartTiolets { get; set; }
        public DbSet<ShoppingCartLift> ShoppingCartLifts { get; set; }
        public DbSet<ShoppingCartBed> ShoppingCartBeds { get; set; }
        public DbSet<ShoppingCartDentalMollage> ShoppingCartDentalMollages { get; set; }
        public DbSet<ShoppingCartEyeMollage> ShoppingCartEyeMollages { get; set; }
        public DbSet<ShoppingCartMollageBreathing> ShoppingCartMollageBreathings { get; set; }
        public DbSet<ShoppingCartMuscleMollage> ShoppingCartMuscleMollages { get; set; }
        public DbSet<ShoppingCartTrolly> ShoppingCartTrollies { get; set; }
        public DbSet<ShoppingCartMassage> ShoppingCartMassages { get; set; }
        public DbSet<ShoppingCartProsthesise> ShoppingCartProsthesises { get; set; }
        public DbSet<ShoppingCartMicroneedlingPen> ShoppingCartMicroneedlingPens { get; set; }
        public DbSet<ShoppingCartSlimmingBelts> ShoppingCartSlimmingBelts { get; set; }
        public DbSet<ShoppingCartGenSurgerie> shoppingCartGenSurgeries { get; set; }
        public DbSet<ShoppingCartOstomyPaste> ShoppingCartOstomyPastes { get; set; }
        public DbSet<ShoppingCartOstomyPowder> ShoppingCartOstomyPowders { get; set; }
        public DbSet<ShoppingCartSutureThread> ShoppingCartSutureThreads { get; set; }
        public DbSet<ShoppingCartUrostomBag> ShoppingCartUrostomBags { get; set; }
        public DbSet<ShoppingCartSurgicalBra> ShoppingCartSurgicalBras { get; set; }
        public DbSet<ShoppingCartHandSanitizer> ShoppingCartHandSanitizers { get; set; }
        public DbSet<ShoppingCartLatex> ShoppingCartLatexes { get; set; }
        public DbSet<ShoppingCartNitrile> ShoppingCartNitriles { get; set; }
        public DbSet<ShoppingCartGlove> ShoppingCartGloves { get; set; }
        public DbSet<ShoppingCartSurface> ShoppingCartSurfaces { get; set; }
        public DbSet<ShoppingCartECGPaper> ShoppingCartECGPapers { get; set; }
        public DbSet<ShoppingCartWashingSet> ShoppingCartWashingSets { get; set; }
        public DbSet<ShoppingCartAbslang> ShoppingCartAbslangs { get; set; }
        public DbSet<ShoppingCartNasalTampon> ShoppingCartNasalTampons { get; set; }
        public DbSet<ShoppingCartEpiduralNeedle> ShoppingCartEpiduralNeedles { get; set; }
        public DbSet<ShoppingCartAcupunctureNeedle> ShoppingCartAcupunctureNeedles { get; set; }

        #endregion



    }
}
