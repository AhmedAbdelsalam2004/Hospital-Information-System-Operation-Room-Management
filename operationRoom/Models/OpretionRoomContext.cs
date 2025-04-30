using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace operationRoom.Models;

public partial class OpretionRoomContext : DbContext
{
    public OpretionRoomContext()
    {
    }

    public OpretionRoomContext(DbContextOptions<OpretionRoomContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Department> Departments { get; set; }

    public virtual DbSet<Doctor> Doctors { get; set; }

    public virtual DbSet<Doctordepartment> Doctordepartments { get; set; }

    public virtual DbSet<Doctorfamily> Doctorfamilies { get; set; }

    public virtual DbSet<Doctorsphonenumber> Doctorsphonenumbers { get; set; }

    public virtual DbSet<Family> Families { get; set; }

    public virtual DbSet<Medicaldevice> Medicaldevices { get; set; }

    public virtual DbSet<Medicaldevicedepartment> Medicaldevicedepartments { get; set; }

    public virtual DbSet<Medicaldeviceoperationroom> Medicaldeviceoperationrooms { get; set; }

    public virtual DbSet<Nurse> Nurses { get; set; }

    public virtual DbSet<Nursedepartment> Nursedepartments { get; set; }

    public virtual DbSet<Operation> Operations { get; set; }

    public virtual DbSet<Operationroom> Operationrooms { get; set; }

    public virtual DbSet<Patient> Patients { get; set; }

    public virtual DbSet<Patientfamily> Patientfamilies { get; set; }

    public virtual DbSet<Patientphonenumber> Patientphonenumbers { get; set; }

    public virtual DbSet<User> Users { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseNpgsql("Host=ep-shiny-frost-a2h8qyeb-pooler.eu-central-1.aws.neon.tech;Port=5432;Database=OpretionRoom;Username=OpretionRoom_owner;Password=npg_fKZFCwoI18ET;Ssl Mode=Require;Trust Server Certificate=true;");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Department>(entity =>
        {
            entity.HasKey(e => e.Departmentnumber).HasName("department_pkey");

            entity.ToTable("department");

            entity.Property(e => e.Departmentnumber).HasColumnName("departmentnumber");
            entity.Property(e => e.Departmentmangerid).HasColumnName("departmentmangerid");
            entity.Property(e => e.Departmentname).HasColumnName("departmentname");

            entity.HasOne(d => d.Departmentmanger).WithMany(p => p.Departments)
                .HasForeignKey(d => d.Departmentmangerid)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("constraint_2");
        });

        modelBuilder.Entity<Doctor>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("doctor_pkey");

            entity.ToTable("doctor");

            entity.Property(e => e.Id)
                .ValueGeneratedNever()
                .HasColumnName("id");
            entity.Property(e => e.Salary).HasColumnName("salary");
            entity.Property(e => e.Supervisorid).HasColumnName("supervisorid");

            entity.HasOne(d => d.IdNavigation).WithOne(p => p.Doctor)
                .HasForeignKey<Doctor>(d => d.Id)
                .HasConstraintName("doctor_userid_fkey");

            entity.HasOne(d => d.Supervisor).WithMany(p => p.InverseSupervisor)
                .HasForeignKey(d => d.Supervisorid)
                .HasConstraintName("doctor_supervisorid_fkey");
        });

        modelBuilder.Entity<Doctordepartment>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("doctordepartment");

            entity.Property(e => e.Did).HasColumnName("did");
            entity.Property(e => e.Dnumber).HasColumnName("dnumber");
            entity.Property(e => e.Startworkingdate).HasColumnName("startworkingdate");

            entity.HasOne(d => d.DidNavigation).WithMany()
                .HasForeignKey(d => d.Did)
                .HasConstraintName("constraint_1");

            entity.HasOne(d => d.DnumberNavigation).WithMany()
                .HasForeignKey(d => d.Dnumber)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("doctordepartment_dnumber_fkey");
        });

        modelBuilder.Entity<Doctorfamily>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("doctorfamily");

            entity.Property(e => e.Did).HasColumnName("did");
            entity.Property(e => e.Fid).HasColumnName("fid");
            entity.Property(e => e.Relation).HasColumnName("relation");

            entity.HasOne(d => d.DidNavigation).WithMany()
                .HasForeignKey(d => d.Did)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("constraint_1");

            entity.HasOne(d => d.FidNavigation).WithMany()
                .HasForeignKey(d => d.Fid)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("doctorfamily_fid_fkey");
        });

        modelBuilder.Entity<Doctorsphonenumber>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("doctorsphonenumbers");

            entity.HasIndex(e => e.Number, "doctorsphonenumbers_number_key").IsUnique();

            entity.Property(e => e.Did).HasColumnName("did");
            entity.Property(e => e.Number)
                .HasMaxLength(11)
                .HasColumnName("number");

            entity.HasOne(d => d.DidNavigation).WithMany()
                .HasForeignKey(d => d.Did)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("constraint_1");
        });

        modelBuilder.Entity<Family>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("family_pkey");

            entity.ToTable("family");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Fname).HasColumnName("fname");
            entity.Property(e => e.Gender)
                .HasMaxLength(1)
                .HasColumnName("gender");
            entity.Property(e => e.Lname).HasColumnName("lname");
        });

        modelBuilder.Entity<Medicaldevice>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("medicaldevice_pkey");

            entity.ToTable("medicaldevice");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Company).HasColumnName("company");
            entity.Property(e => e.Maintenanceperiod).HasColumnName("maintenanceperiod");
            entity.Property(e => e.Model).HasColumnName("model");
            entity.Property(e => e.Name).HasColumnName("name");
            entity.Property(e => e.Number).HasColumnName("number");
            entity.Property(e => e.Powerconsumption).HasColumnName("powerconsumption");
            entity.Property(e => e.Purchasedate).HasColumnName("purchasedate");
            entity.Property(e => e.Purchaseprice).HasColumnName("purchaseprice");
        });

        modelBuilder.Entity<Medicaldevicedepartment>(entity =>
        {
            entity.HasKey(e => e.Mdid).HasName("medicaldevicedepartment_pkey");

            entity.ToTable("medicaldevicedepartment");

            entity.Property(e => e.Mdid)
                .ValueGeneratedNever()
                .HasColumnName("mdid");
            entity.Property(e => e.Dnumber).HasColumnName("dnumber");

            entity.HasOne(d => d.DnumberNavigation).WithMany(p => p.Medicaldevicedepartments)
                .HasForeignKey(d => d.Dnumber)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("medicaldevicedepartment_dnumber_fkey");

            entity.HasOne(d => d.Md).WithOne(p => p.Medicaldevicedepartment)
                .HasForeignKey<Medicaldevicedepartment>(d => d.Mdid)
                .HasConstraintName("medicaldevicedepartment_mdid_fkey");
        });

        modelBuilder.Entity<Medicaldeviceoperationroom>(entity =>
        {
            entity.HasKey(e => e.Mdid).HasName("medicaldeviceoperationroom_pkey");

            entity.ToTable("medicaldeviceoperationroom");

            entity.Property(e => e.Mdid)
                .ValueGeneratedNever()
                .HasColumnName("mdid");
            entity.Property(e => e.Orid).HasColumnName("orid");

            entity.HasOne(d => d.Md).WithOne(p => p.Medicaldeviceoperationroom)
                .HasForeignKey<Medicaldeviceoperationroom>(d => d.Mdid)
                .HasConstraintName("medicaldeviceoperationroom_mdid_fkey");

            entity.HasOne(d => d.Or).WithMany(p => p.Medicaldeviceoperationrooms)
                .HasForeignKey(d => d.Orid)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("medicaldeviceoperationroom_orid_fkey");
        });

        modelBuilder.Entity<Nurse>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("nurses_pkey");

            entity.ToTable("nurses");

            entity.HasIndex(e => e.Ssn, "nurses_ssn_key").IsUnique();

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Address).HasColumnName("address");
            entity.Property(e => e.Birthdate).HasColumnName("birthdate");
            entity.Property(e => e.Fname).HasColumnName("fname");
            entity.Property(e => e.Gender)
                .HasMaxLength(1)
                .HasColumnName("gender");
            entity.Property(e => e.Lname).HasColumnName("lname");
            entity.Property(e => e.Salary).HasColumnName("salary");
            entity.Property(e => e.Ssn)
                .HasMaxLength(14)
                .HasColumnName("ssn");
            entity.Property(e => e.Status)
                .HasMaxLength(1)
                .HasColumnName("status");
        });

        modelBuilder.Entity<Nursedepartment>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("nursedepartment");

            entity.Property(e => e.Dnumber).HasColumnName("dnumber");
            entity.Property(e => e.Nid).HasColumnName("nid");
            entity.Property(e => e.Startworkingdate).HasColumnName("startworkingdate");

            entity.HasOne(d => d.DnumberNavigation).WithMany()
                .HasForeignKey(d => d.Dnumber)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("nursedepartment_dnumber_fkey");

            entity.HasOne(d => d.NidNavigation).WithMany()
                .HasForeignKey(d => d.Nid)
                .HasConstraintName("nursedepartment_nid_fkey");
        });

        modelBuilder.Entity<Operation>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("operation_pkey");

            entity.ToTable("operation");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Cost).HasColumnName("cost");
            entity.Property(e => e.Did).HasColumnName("did");
            entity.Property(e => e.Duration).HasColumnName("duration");
            entity.Property(e => e.Mdid).HasColumnName("mdid");
            entity.Property(e => e.Nid).HasColumnName("nid");
            entity.Property(e => e.Opdate).HasColumnName("opdate");
            entity.Property(e => e.Opname).HasColumnName("opname");
            entity.Property(e => e.Oproom).HasColumnName("oproom");
            entity.Property(e => e.Optime).HasColumnName("optime");
            entity.Property(e => e.Pid).HasColumnName("pid");
            entity.Property(e => e.Severity).HasColumnName("severity");

            entity.HasOne(d => d.DidNavigation).WithMany(p => p.Operations)
                .HasForeignKey(d => d.Did)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("constraint_1");

            entity.HasOne(d => d.Md).WithMany(p => p.Operations)
                .HasForeignKey(d => d.Mdid)
                .HasConstraintName("operation_mdid_fkey");

            entity.HasOne(d => d.NidNavigation).WithMany(p => p.Operations)
                .HasForeignKey(d => d.Nid)
                .HasConstraintName("operation_nid_fkey");

            entity.HasOne(d => d.OproomNavigation).WithMany(p => p.Operations)
                .HasForeignKey(d => d.Oproom)
                .HasConstraintName("operation_oproom_fkey");

            entity.HasOne(d => d.PidNavigation).WithMany(p => p.Operations)
                .HasForeignKey(d => d.Pid)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("constraint_2");
        });

        modelBuilder.Entity<Operationroom>(entity =>
        {
            entity.HasKey(e => e.Number).HasName("operationroom_pkey");

            entity.ToTable("operationroom");

            entity.Property(e => e.Number).HasColumnName("number");
        });

        modelBuilder.Entity<Patient>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("patient_pkey");

            entity.ToTable("patient");

            entity.Property(e => e.Id)
                .ValueGeneratedNever()
                .HasColumnName("id");
            entity.Property(e => e.Bloodgroup)
                .HasMaxLength(3)
                .HasColumnName("bloodgroup");
            entity.Property(e => e.Chroincdiseases).HasColumnName("chroincdiseases");
            entity.Property(e => e.Insurance).HasColumnName("insurance");
            entity.Property(e => e.Smoker).HasColumnName("smoker");

            entity.HasOne(d => d.IdNavigation).WithOne(p => p.Patient)
                .HasForeignKey<Patient>(d => d.Id)
                .HasConstraintName("patient_userid_fkey");
        });

        modelBuilder.Entity<Patientfamily>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("patientfamily");

            entity.Property(e => e.Fid).HasColumnName("fid");
            entity.Property(e => e.Pid).HasColumnName("pid");
            entity.Property(e => e.Relation).HasColumnName("relation");

            entity.HasOne(d => d.FidNavigation).WithMany()
                .HasForeignKey(d => d.Fid)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("patientfamily_fid_fkey");

            entity.HasOne(d => d.PidNavigation).WithMany()
                .HasForeignKey(d => d.Pid)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("constraint_1");
        });

        modelBuilder.Entity<Patientphonenumber>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("patientphonenumbers");

            entity.HasIndex(e => e.Number, "patientphonenumbers_number_key").IsUnique();

            entity.Property(e => e.Number)
                .HasMaxLength(11)
                .HasColumnName("number");
            entity.Property(e => e.Pid).HasColumnName("pid");

            entity.HasOne(d => d.PidNavigation).WithMany()
                .HasForeignKey(d => d.Pid)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("constraint_1");
        });

        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("User_pkey");

            entity.ToTable("users");

            entity.HasIndex(e => e.Email, "User_Email_key").IsUnique();

            entity.HasIndex(e => e.Ssn, "User_ssn_key").IsUnique();

            entity.Property(e => e.Id)
                .HasDefaultValueSql("nextval('\"User_id_seq\"'::regclass)")
                .HasColumnName("id");
            entity.Property(e => e.Address).HasColumnName("address");
            entity.Property(e => e.Birthdate).HasColumnName("birthdate");
            entity.Property(e => e.Email).HasColumnName("email");
            entity.Property(e => e.Fname).HasColumnName("fname");
            entity.Property(e => e.Gender)
                .HasMaxLength(1)
                .HasColumnName("gender");
            entity.Property(e => e.Lname).HasColumnName("lname");
            entity.Property(e => e.Password).HasColumnName("password");
            entity.Property(e => e.Ssn)
                .HasMaxLength(14)
                .HasColumnName("ssn");
            entity.Property(e => e.Status)
                .HasMaxLength(1)
                .HasColumnName("status");
            entity.Property(e => e.Usertype)
                .HasMaxLength(10)
                .HasColumnName("usertype");

            entity.HasOne(d => d.IdNavigation).WithOne(p => p.InverseIdNavigation)
                .HasForeignKey<User>(d => d.Id)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("constraint_1");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
