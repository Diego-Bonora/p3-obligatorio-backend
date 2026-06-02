using LogicaNegocio.Entidades;

namespace LogicaNegocio.InterfacesCasoDeUso;

public interface IEquipmentEvaluationService
{
    (string indicator, string detail) Evaluate(Loan loan, CelestialObject celestialObject);
}
