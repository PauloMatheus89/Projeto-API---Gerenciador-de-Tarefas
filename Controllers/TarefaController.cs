using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using DesafioDioApi.Context;
using DesafioDioApi.Entities;
using DesafioDioApi.Enums;
using Microsoft.AspNetCore.Mvc;

namespace DesafioDioApi.Controllers
{
    [ApiController]
[Route("api/[controller]")]
public class TarefaController : ControllerBase
{
    private GerenciadorContext _tarefas;

    public TarefaController(GerenciadorContext tarefas)
    {
        _tarefas = tarefas;
    }

    [HttpPost]
    public IActionResult Create(Tarefa tarefa)
    {
        _tarefas.Add(tarefa);
        _tarefas.SaveChanges();
        return Ok(tarefa);
    }

    [HttpGet("{id}")]
    public IActionResult GetById(int id)
    {
        var tarefaBanco = _tarefas.Tarefas.Find(id);
        if (tarefaBanco == null) return NotFound();
        return Ok(tarefaBanco);
    }

    [HttpGet("nome/{titulo}")]  // rota única
    public IActionResult GetByName(string titulo)
    {
        var tarefasBanco = _tarefas.Tarefas.Where(x => x.Titulo == titulo);
        if (!tarefasBanco.Any()) return NotFound();
        return Ok(tarefasBanco);
    }

    [HttpGet("status/{status}")]  // rota única
    public IActionResult GetByStatus(EnumStatus status)
    {
        var tarefasBanco = _tarefas.Tarefas.Where(x => x.Status == status);
        if (!tarefasBanco.Any()) return NotFound();
        return Ok(tarefasBanco);
    }

    [HttpGet("data/{data}")]  // rota única
    public IActionResult GetByDate(DateTime data)
    {
        var tarefasBanco = _tarefas.Tarefas.Where(x => x.Data == data);
        if (!tarefasBanco.Any()) return NotFound();
        return Ok(tarefasBanco);
    }

    [HttpGet("todas")]  // rota única
    public IActionResult GetAllTarefas()
    {
        var tarefasBanco = _tarefas.Tarefas.ToList();
        return Ok(tarefasBanco);
    }

    [HttpPut("{id}")]
    public IActionResult Update(int id, Tarefa tarefa)
    {
        var tarefaBanco = _tarefas.Tarefas.Find(id);
        if (tarefaBanco == null) return NotFound();

        tarefaBanco.Data = tarefa.Data;
        tarefaBanco.Status = tarefa.Status;
        tarefaBanco.Descricao = tarefa.Descricao;
        tarefaBanco.Titulo = tarefa.Titulo;

        _tarefas.Tarefas.Update(tarefaBanco);
        _tarefas.SaveChanges();
        return Ok(tarefaBanco);
    }

    [HttpDelete("{id}")]
    public IActionResult Delete(int id)
    {
        var tarefaBanco = _tarefas.Tarefas.Find(id);
        if (tarefaBanco == null) return NotFound();

        _tarefas.Tarefas.Remove(tarefaBanco);
        _tarefas.SaveChanges();
        return NoContent();
    }
}

}