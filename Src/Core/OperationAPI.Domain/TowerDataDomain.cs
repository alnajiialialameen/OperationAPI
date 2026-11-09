using OperationAPI.Domain.Common;
using System.Globalization;

namespace OperationAPI.Domain
{
       public class TowerDataStartUpDomain : BaseDomain
       {
        public int? AirLineId { get; set; }

        public string? FlightNoName { get; set; }

        public int? AircraftRegId { get; set; }
        public int? FidsFlightId { get; set; }
        public bool? IsConsumed { get; set; }

        
        //public int? AirportIdFrom { get; set; }  //====

        public int? AirportIdTo { get; set; }

        //public int? FlightTypeD { get; set; }

        //public int? FlightTypeL { get; set; }

        //public DateTime? LandingDate { get; set; }  //====

        public DateTime? TakeOffDate { get; set; }

        public int? Status { get; set; }

        public DateOnly? Date { get; set; }

        public TimeOnly? Ata { get; set; }

       //public TimeOnly? Atd { get; set; }   //====

        //public int? Pob { get; set; }

        //public int? Qbd { get; set; }

        //public int? TripTypeId { get; set; }

        //public string? LandingPermission { get; set; }

        public int? CompanyInfoId { get; set; }

        //public string? Note { get; set; }

        //public string? CreatedBy { get; set; }

        //public DateTime? CreationDate { get; set; }

        //public string? UpdatedBy { get; set; }

        //public DateTime? UpdatingDate { get; set; }
    }


    public class TowerDataViewDomain : BaseDomain
    {
        public int? AirLineId { get; set; }
        public string? FlightNoName { get; set; }
        public int? AircraftRegId { get; set; }
        public int? FidsFlightId { get; set; }
        public int? AirportIdTo { get; set; }
        public int? AirportIdFrom { get; set; }
        public DateTime? LandingDate { get; set; }
        public DateTime? TakeOffDate { get; set; }
        public int? Status { get; set; }
        public DateOnly? Date { get; set; }
        public TimeOnly? Ata { get; set; }
        public TimeOnly? Atd { get; set; }
        public int? CompanyInfoId { get; set; }

        // الحقول الإضافية المفلطحة (Flattened)
        public string? Registration { get; set; }
        public string? AirportFromNameAr { get; set; }
        public string? AirportFromNameEn { get; set; }
        public string? AirportToNameAr { get; set; }
        public string? AirportToNameEn { get; set; }
        public string? AirLineNameEn { get; set; }
        //public string? AirLineNameAr { get; set; }

        public int? OfficerDataId { get; set; }
        public int? RequestStatus { get; set; }
        public bool? IsAnyRequestNotAccepted { get; set; }
        public bool? IsAnyRequestNotConfirm { get; set; }

        public List<RequestDetailDomain> RequestDetails { get; set; } = new();
    }




    public class InitialDataDomain : BaseDomain
    {
        public int? AirLineId { get; set; }
        public string? FlightNoName { get; set; }
        public int? AircraftRegId { get; set; }
        public int? AirportIdTo { get; set; }
        public DateOnly? Date { get; set; }
        public int? CompanyInfoId { get; set; }
        public int? FidsFlightId { get; set; }
        
    }

    public class DepartureInitialDomain : BaseDomain
    {
        public int? AircraftRegId { get; set; }
        public DateTime? TakeOffDate { get; set; }
        public TimeOnly? Atd { get; set; }
    }

    public class LandingInitialDomain : BaseDomain
    {
        public int? AircraftRegId { get; set; }
        public DateTime? LandingDate { get; set; }
        public TimeOnly? Ata { get; set; }
    }


    public class TowerDataDomain : BaseDomain
    {
        public int? AirLineId { get; set; }
        public int? AircraftRegId { get; set; }
        public int? AirportIdFrom { get; set; }
        public int? AirportIdTo { get; set; }
        public DateTime? LandingDate { get; set; }
        public DateTime? TakeOffDate { get; set; }
        public int? Status { get; set; }
        public DateOnly? Date { get; set; }
        public TimeOnly? Ata { get; set; }
        public TimeOnly? Atd { get; set; }
        public int? TripTypeId { get; set; }
        public int? CompanyInfoId { get; set; }
        public int? FidsFlightId { get; set; }
        public string? FlightNoName { get; set; }
        public bool? IsOfficerConfirmed { get; set; }
        
        public string? CreatedBy { get; set; }

        public DateTime? CreationDate { get; set; }

        public string? UpdatedBy { get; set; }

        public DateTime? UpdatingDate { get; set; }

        public bool IsAnyRequestNotAccepted { get; set; }
        public bool IsAnyRequestNotConfirm { get; set; }
        public int RequestStatus { get; set; }
    }

    public class TowerDataDetailDomain : BaseDomain
    {
        //public int? AirLineId { get; set; }
        public string? AirLineName { get; set; }

        //public int? AircraftRegId { get; set; }
        public string? AircraftRegName { get; set; }


        //public int? AirportIdFrom { get; set; }
        public string? AirportIdFromName { get; set; }

        //public int? AirportIdTo { get; set; }
        public string? AirportIdToName { get; set; }


        public DateTime? LandingDate { get; set; }
        public DateTime? TakeOffDate { get; set; }
        public int? Status { get; set; }
        public DateOnly? Date { get; set; }
        public TimeOnly? Ata { get; set; }
        public TimeOnly? Atd { get; set; }
        public int? TripTypeId { get; set; }
        public int? CompanyInfoId { get; set; }
        public int? FidsFlightId { get; set; }
        public string? FlightNoName { get; set; }
        public bool? IsOfficerConfirmed { get; set; }

        public string? CreatedBy { get; set; }

        public DateTime? CreationDate { get; set; }

        public string? UpdatedBy { get; set; }

        public DateTime? UpdatingDate { get; set; }

        public bool IsAnyRequestNotAccepted { get; set; }
        public bool IsAnyRequestNotConfirm { get; set; }
        public int RequestStatus { get; set; }

        public List<ServiceRequestDetailViewDomain> ServiceRequestDetails { get; set; } = new();
    }

    public class ListDomain : BaseDomain
    {
        public string? Name { get; set; }
   
    }


}
