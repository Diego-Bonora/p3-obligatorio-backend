using LogicaAplicacion.Dtos.Booking;
using LogicaNegocio.Excepciones;
using LogicaNegocio.Excepciones.Loan;
using LogicaNegocio.InterfacesCasoDeUso;
using LogicaNegocio.InterfacesRepositorio;

namespace LogicaAplicacion.CasosUso.Booking;

public class EvaluateBooking : ICUEvaluate<EvaluateBookingDto, AIEvaluationResultDto>
{
    private readonly IRepositorioLoan _repoLoan;
    private readonly IRepositorioCelestialObject _repoCelestialObject;
    private readonly IEquipmentEvaluationService _evaluationService;

    public EvaluateBooking(IRepositorioLoan repoLoan, IRepositorioCelestialObject repoCelestialObject, IEquipmentEvaluationService evaluationService)
    {
        _repoLoan = repoLoan;
        _repoCelestialObject = repoCelestialObject;
        _evaluationService = evaluationService;
    }

    public AIEvaluationResultDto Ejecutar(EvaluateBookingDto dto)
    {
        var loan = _repoLoan.GetById(dto.LoanId)
            ?? throw new LoanNotFoundException("Préstamo no encontrado.");

        var celestialObject = _repoCelestialObject.GetById(dto.CelestialObjectId)
            ?? throw new CelestialObjectNotFoundException("Objeto celeste no encontrado.");

        var (indicator, detail) = _evaluationService.Evaluate(loan, celestialObject);
        return new AIEvaluationResultDto(indicator, detail);
    }
}
