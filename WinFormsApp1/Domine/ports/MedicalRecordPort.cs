using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WinFormsApp1.Domine.model;
using WinFormsApp1.Domine.ports;

namespace WinFormsApp1.Domine.ports
{
    internal interface MedicalRecordPort
    {
        void Save(MedicalRecord record);

        MedicalOrder FindByNumber(string orderNumber);

        List<MedicalRecord> FindById(string document);
        object FindByDocument(long document);
        void Update(List<MedicalRecord> existingRecord);
        MedicalRecord FindById(object patientId);
        void Update(MedicalRecord existingRecord);
    }
}
