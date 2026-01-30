function loadEmployees(){
$.ajax({
        url: '/api/Employee/GetAllEmployees', // Controller action that returns JSON
        type: 'GET',
        dataType: 'json',
        success: function(data) {
            if(data.length === 0) {
                $('#employeesTable tbody').append(
                    '<tr><td colspan="8" class="text-center">No employees found.</td></tr>'
                );
                return;
            }
            var tbody = $('#employeesTable tbody');
            tbody.empty(); // clear if anything is there
            $.each(data, function(index, emp) {
                tbody.append(
                    '<tr>' +
                        '<td>' + emp.employeeNumber + '</td>' +
                        '<td>' + emp.lastName + '</td>' +
                        '<td>' + emp.firstName + '</td>' +
                        '<td>' + emp.middleName + '</td>' +
                        '<td>' + emp.birthday + '</td>' +
                        '<td>' + emp.dailyRate + '</td>' +
                        '<td>' + emp.workingDays + '</td>' +
                        '<td class="text-center">' +
                            '<button class="btn btn-sm btn-primary edit-btn me-1" data-id="' + emp.id + '">Edit</button>' +
                            '<button class="btn btn-sm btn-danger delete-btn" data-id="' + emp.id + '">Delete</button>' + '&nbsp;' +
                            '<button type="button" class="btn btn-sm btn-info compute-btn" data-id="' + emp.id + '">Compute</button>' +                    
                        '</td>' +
                    '</tr>'
                );
            });
        },
        error: function(err) {
            console.error('Error fetching employees:', err);
        }
    });
}

function AddEmployee(){
    event.preventDefault(); // prevent default form submission
    var id = $('#employeeId').val();

    // Remove previous invalid highlights
    $('#addEmployeeForm .form-control').removeClass('is-invalid');

    // Collect data from form
    var formData = {
        first_name: $('#firstNameId').val().trim(),
        last_name: $('#lastNameId').val().trim(),
        middle_name: $('#middleNameId').val().trim(),
        birthday: $('#birthdayId').val() ? $('#birthdayId').val() : null,  // format: YYYY-MM-DD
        daily_rate: parseFloat($('#dailyRateId').val()) || 0, // convert to decimal
        working_days: $('#workingDaysId').val().trim()
    };

    var url = id ? `/api/Employee/UpdateEmployee?id=${id}` : `/api/Employee/AddEmployee`;

    var method = id ? 'PUT' : 'POST';

    $.ajax({
        url: url,
        type: method,
        contentType: 'application/json', 
        data: JSON.stringify(formData),
        success: function(response) {
            console.log('Response:', response);
            if (response.success) {
                if(response.added){
                    $('#addEmployee').modal('hide');
                    Swal.fire({
                        icon: 'success',
                        title: 'Employee Added!',
                        timer: 2000,
                        showConfirmButton: false
                    });
                } else if(response.update){
                    $('#addEmployee').modal('hide');
                    Swal.fire({
                        icon: 'success',
                        title: 'Employee Updated!',
                        timer: 2000,
                        showConfirmButton: false
                    });
                }
            }
            loadEmployees(); // reload table

        },
        error: function(err) {
            if (err.status === 400 && err.responseJSON?.errors) {
                let errors = [];
                for (let key in err.responseJSON.errors) {
                    errors = errors.concat(err.responseJSON.errors[key]);
                }

                Swal.fire({
                    icon: 'error',
                    title: 'Saving Error',
                    html: errors.join("<br>")
                });

                // highlight fields
                if(errors.some(e => e.includes("First name"))) $('#firstNameId').addClass('is-invalid');
                if(errors.some(e => e.includes("Last name"))) $('#lastNameId').addClass('is-invalid');
                if(errors.some(e => e.includes("model"))) $('#birthdayId').addClass('is-invalid');
                if(errors.some(e => e.includes("Daily rate"))) $('#dailyRateId').addClass('is-invalid');
                if(errors.some(e => e.includes("Working days"))) $('#workingDaysId').addClass('is-invalid');
            } 
        
        }
    });
}

function UpdateEmployee(empId){
    $('#addEmployeeForm').attr('action', '/api/Employee/' + empId);

    $.ajax({
        url: '/api/Employee/getEmployeeDetailstoEdit?id=' + empId,
        type: 'GET',
        success: function(emp) {
            $('#employeeId').val(emp.id);
            $('#firstNameId').val(emp.firstName);
            $('#lastNameId').val(emp.lastName);
            $('#middleNameId').val(emp.middleName);
            $('#birthdayId').val(emp.birthday);
            $('#dailyRateId').val(emp.dailyRate);
            $('#workingDaysId').val(emp.workingDays);

            $('#addEmployee').modal('show');
            $('#addEmployee .modal-title').text('Edit Employee');
        }
    });
}

function DeleteEmployee(empId){
    $.ajax({
            url: '/api/Employee/getEmployeeDetailstoDelete?id=' + empId,
            type: 'GET',
            success: function(emp) {    
                Swal.fire({
                    title: 'Are you sure?',
                    html: `You are about to delete employee: <strong>${emp.firstName} ${emp.lastName}</strong>`,
                    icon: 'warning',
                    showCancelButton: true,
                    confirmButtonColor: '#d33',
                    cancelButtonColor: '#3085d6',
                    confirmButtonText: 'Yes, delete it!'
                }).then((result) => {
                    if (result.isConfirmed) {
                        $.ajax({
                            url: '/api/Employee/DeleteEmployee/' + empId,
                            type: 'DELETE',
                            success: function(response) {
                                if (response.success) {
                                    Swal.fire({
                                        icon: 'success',
                                        title: 'Deleted!',
                                        text: 'Employee has been deleted.',
                                        timer: 2000,
                                        showConfirmButton: false
                                    });
                                    loadEmployees(); // reload table
                                }
                            },
                            error: function(err) {
                                console.error('Error deleting employee:', err);
                            }
                        });
                    }
                });
            }
        });

}

function getEmployeeToComputeSalary(empId){
    $.ajax({
        url: '/api/Employee/getEmployeeDetailstoCompute?id=' + empId,
        type: 'GET',
        success: function(emp) {
            $('#calcEmpId').val(emp.id);
            $('#empName').val(emp.firstName + ' ' + emp.lastName);
            $('#calcDailyRate').val(emp.dailyRate);
            $('#empBirthday').val(emp.birthday);
            $('#calcWorkingDay').val(emp.workingDays);

            $('#computeSalary').modal('show');
        },
        error: function() {
            Swal.fire('Error', 'Could not load employee data', 'error');
        }
    });
}


function computeSalary() {
    const empId = $('#calcEmpId').val();
    const fromDate = $('#payPeriodFrom').val();
    const toDate = $('#payPeriodTo').val();
    const dailyRate = parseFloat($('#calcDailyRate').val());
    const workingDays = ($('#calcWorkingDay').val());
    const birthday = $('#empBirthday').val();

    if (!fromDate || !toDate) return;

    const url = `/api/Employee/ComputePayroll?start_date=${fromDate}&end_date=${toDate}&daily_rate=${dailyRate}&working_days=${workingDays}&birthday=${birthday}`;

    $.ajax({
        url: url,
        type: 'GET',
        success: function(data) {
            console.log('Computation Result:', data);            
            if (data.birthdayBonus > 0) {
                $('#birthdayAlert').removeClass('d-none').text(`🎂 Birthday Bonus added: ₱${data.birthdayBonus}`);
            } else {
                $('#birthdayAlert').addClass('d-none');
            }

            $('#calcTotalResult').text('₱ ' + data.totalPay.toLocaleString(undefined, { 
                minimumFractionDigits: 2 
            }));
        }
    });
}

function resetModal(){
    $('#addEmployeeForm')[0].reset();
    $('#employeeId').val(''); 
    $('#addEmployeeForm').trigger("reset");
    $('#calcTotalResult').text('₱ 0.00');
    $('#birthdayAlert').addClass('d-none').text('');
    $('#calcEmpId').val('');
    $('#calcDailyRate').val('');
    $('#empBirthday').val('');
    $('#calcWorkingDay').val('');
}