namespace PFPME.ApplicationCoreOB.Shared
{
    public static class Result
    {
        public static IActionResult NotImplemented(object objname)
        {
            throw new NotImplementedException($"Cette méthode {objname} ne doit pas être appelée.");
        }

        public static IActionResult NotFound(object objname)
        {
            return new NotFoundObjectResult($"Aucun élément trouver pour {objname}.");
        }

        public static IActionResult NotFound(object objname, object id)
        {
            return new NotFoundObjectResult($"L'élément demandé {objname} avec l'ID {id} est introuvable.");
        }
    }
}
