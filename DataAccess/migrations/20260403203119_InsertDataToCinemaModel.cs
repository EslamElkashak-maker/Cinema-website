using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Cinema_website.DataAccess.migrations
{
    /// <inheritdoc />
    public partial class InsertDataToCinemaModel : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("insert into Cinemas (name, location, image) values ('Twinder', 'error: undefined method `first'' for nil:NilClass', 'http://dagondesign.com/ut/ultrices/vel/augue/vestibulum.xml?in=sapien&consequat=cursus&ut=vestibulum&nulla=proin&sed=eu&accumsan=mi&felis=nulla&ut=ac&at=enim&dolor=in&quis=tempor&odio=turpis&consequat=nec&varius=euismod&integer=scelerisque&ac=quam&leo=turpis&pellentesque=adipiscing&ultrices=lorem&mattis=vitae&odio=mattis&donec=nibh&vitae=ligula&nisi=nec&nam=sem&ultrices=duis&libero=aliquam&non=convallis&mattis=nunc&pulvinar=proin&nulla=at&pede=turpis&ullamcorper=a&augue=pede&a=posuere&suscipit=nonummy&nulla=integer&elit=non&ac=velit&nulla=donec&sed=diam&vel=neque&enim=vestibulum&sit=eget&amet=vulputate&nunc=ut&viverra=ultrices&dapibus=vel&nulla=augue&suscipit=vestibulum&ligula=ante&in=ipsum&lacus=primis&curabitur=in&at=faucibus&ipsum=orci&ac=luctus&tellus=et&semper=ultrices&interdum=posuere&mauris=cubilia&ullamcorper=curae&purus=donec&sit=pharetra&amet=magna&nulla=vestibulum&quisque=aliquet&arcu=ultrices&libero=erat&rutrum=tortor&ac=sollicitudin');" +
                "  insert into Cinemas (name, location, image) values ('Eare', 'error: undefined method `first'' for nil:NilClass', 'https://cam.ac.uk/ligula/suspendisse.xml?proin=aenean&interdum=sit&mauris=amet&non=justo&ligula=morbi&pellentesque=ut&ultrices=odio&phasellus=cras&id=mi&sapien=pede&in=malesuada&sapien=in&iaculis=imperdiet&congue=et&vivamus=commodo&metus=vulputate&arcu=justo&adipiscing=in&molestie=blandit&hendrerit=ultrices&at=enim&vulputate=lorem&vitae=ipsum&nisl=dolor&aenean=sit&lectus=amet&pellentesque=consectetuer&eget=adipiscing&nunc=elit&donec=proin&quis=interdum&orci=mauris&eget=non&orci=ligula&vehicula=pellentesque&condimentum=ultrices&curabitur=phasellus&in=id&libero=sapien&ut=in&massa=sapien&volutpat=iaculis&convallis=congue&morbi=vivamus&odio=metus&odio=arcu&elementum=adipiscing&eu=molestie&interdum=hendrerit&eu=at&tincidunt=vulputate&in=vitae&leo=nisl&maecenas=aenean&pulvinar=lectus&lobortis=pellentesque&est=eget&phasellus=nunc&sit=donec&amet=quis&erat=orci&nulla=eget&tempus=orci&vivamus=vehicula&in=condimentum&felis=curabitur&eu=in&sapien=libero&cursus=ut&vestibulum=massa&proin=volutpat&eu=convallis&mi=morbi&nulla=odio&ac=odio&enim=elementum&in=eu&tempor=interdum&turpis=eu&nec=tincidunt&euismod=in&scelerisque=leo&quam=maecenas&turpis=pulvinar&adipiscing=lobortis&lorem=est&vitae=phasellus&mattis=sit&nibh=amet&ligula=erat&nec=nulla&sem=tempus&duis=vivamus&aliquam=in&convallis=felis'); " +
                " insert into Cinemas (name, location, image) values ('Midel', 'error: undefined method `first'' for nil:NilClass', 'http://npr.org/purus/aliquet/at/feugiat.json?libero=donec&quis=odio&orci=justo&nullam=sollicitudin&molestie=ut&nibh=suscipit&in=a&lectus=feugiat&pellentesque=et&at=eros&nulla=vestibulum&suspendisse=ac&potenti=est&cras=lacinia&in=nisi&purus=venenatis&eu=tristique&magna=fusce&vulputate=congue&luctus=diam&cum=id&sociis=ornare&natoque=imperdiet&penatibus=sapien&et=urna&magnis=pretium&dis=nisl&parturient=ut&montes=volutpat&nascetur=sapien&ridiculus=arcu&mus=sed&vivamus=augue&vestibulum=aliquam&sagittis=erat&sapien=volutpat&cum=in&sociis=congue&natoque=etiam&penatibus=justo&et=etiam&magnis=pretium&dis=iaculis&parturient=justo&montes=in&nascetur=hac&ridiculus=habitasse&mus=platea&etiam=dictumst&vel=etiam&augue=faucibus&vestibulum=cursus&rutrum=urna&rutrum=ut&neque=tellus&aenean=nulla&auctor=ut&gravida=erat&sem=id&praesent=mauris&id=vulputate&massa=elementum&id=nullam&nisl=varius&venenatis=nulla&lacinia=facilisi&aenean=cras&sit=non&amet=velit&justo=nec&morbi=nisi&ut=vulputate&odio=nonummy&cras=maecenas&mi=tincidunt&pede=lacus&malesuada=at&in=velit&imperdiet=vivamus&et=vel&commodo=nulla&vulputate=eget&justo=eros&in=elementum&blandit=pellentesque&ultrices=quisque&enim=porta&lorem=volutpat&ipsum=erat&dolor=quisque&sit=erat&amet=eros&consectetuer=viverra&adipiscing=eget'); " +
                " insert into Cinemas (name, location, image) values ('Brightbean', 'error: undefined method `first'' for nil:NilClass', 'http://lulu.com/posuere/felis/sed/lacus/morbi/sem.js?erat=justo');  ");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("TRUNCATE TABLE Cinemas");
        }
    }
}
