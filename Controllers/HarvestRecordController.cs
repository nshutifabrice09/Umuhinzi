using Microsoft.AspNetCore.Mvc;
using Umuhinzi.Dtos;
using Umuhinzi.Services;

namespace Umuhinzi.Controller;

[ApiController]
[Route("api/harvestRecords")]
public class HarvestRecordController(IHarvestRecordService harvestRecordservice) : ControllerBase
{

}
