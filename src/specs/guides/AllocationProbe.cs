#:project ../../Domain/Domain/Domain.csproj
#:property PublishAot=false

using BE.CQRS.Domain;
using BE.CQRS.Domain.Configuration;
using BE.CQRS.Domain.DomainObjects;
using BE.CQRS.Domain.Events;
using BE.CQRS.Domain.States;
using BE.CQRS.Domain.Events.Handlers;
using BE.CQRS.Domain.Conventions;

var source = new Aggregate("1");
var activator = new ActivatorDomainObjectActivator();
source.ApplyConfig(new(), new(activator,activator), new StateEventMapping(), null);
var sample = new Added();
for (int i = 0; i < 1000; i++) source.ApplyEvent(sample);
var handler = new ConventionEventHandler(Activator.CreateInstance,typeof(Projection).Assembly);
Measure("state/1000", () => {if(source.State<Counter>().AppliedEvents != 1000) throw new Exception();});
Measure("dispatch/1000", () => {for(int j=0;j<1000;j++)handler.HandleAsync(sample).GetAwaiter().GetResult();});
static void Measure(string name, Action run){
 for(int i=0;i<30;i++) run();
 long start = GC.GetAllocatedBytesForCurrentThread();
 for(int i=0;i<100;i++) run();
 long bytes = GC.GetAllocatedBytesForCurrentThread()-start;
 Console.WriteLine($"{name} {bytes/100} B");
}
public class Added : EventBase {}
public class Aggregate(string id) : DomainObjectBase(id);
public class Counter : StateBase {public void On(Added e) {}}
[Denormalizer] public class Projection {public void On(Added e) {}}
