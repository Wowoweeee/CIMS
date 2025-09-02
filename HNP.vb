Imports System.Drawing.Printing

Public Class HNP

    ' Declare a TextBox for displaying the text
    Private ReadOnly txtContent As New TextBox()

    ' Declare a PrintDocument object
    Private WithEvents printDoc As New PrintDocument()

    Private Sub FormProgram_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ' Make sure the panel is visible when the form loads
        Panel1.Visible = True

        ' Optional: Set the background color of the form to white (if not already done)
        Me.BackColor = Color.White
    End Sub

    Private Sub Panel1_Paint(sender As Object, e As PaintEventArgs) Handles Panel1.Paint
        ' Set the background color of the form to white
        Panel1.BackColor = Color.FromArgb(179, 229, 252)


        ' Set up the TextBox properties
        With txtContent
            .Multiline = True
            .ScrollBars = ScrollBars.Vertical ' Enable vertical scrolling
            .ReadOnly = True ' Make the TextBox read-only
            .Dock = DockStyle.Fill ' Fill the panel
            .Padding = New Padding(10) ' Optional: Adjust padding
            .BackColor = Color.White ' Set TextBox background color to white
            .ForeColor = Color.Black ' Set TextBox text color to black for better readability
            .Text = "XAVIER ACADEMY" & vbCrLf &
                     "The School Health Nursing Program" & vbCrLf &
                     "(adapted and modified from 1997 DepEd School Health Manual)" & vbCrLf & vbCrLf &
                     "The holistic approach to strengthen health and nutrition is attained through the Redesigned Approach in School Health Nursing (RASHN)
                     officially adopted through DECS Memorandum No. 37, series 1991. This is restricted procedure in providing school health nursing services with 
                     a considerable length of time spent for the activities done in a package during the school visits of the nurse. The RASHN is based on the philosophy 
                     that the academic performance of the pupils and the instructional outcomes are determined by the quality of health of the school
                     population and the community where they come from." & vbCrLf & vbCrLf &
                     "General Objective:" & vbCrLf &
                     "Provide quality nursing service and education to develop the child physically, mentally, socially and 
                     spiritually healthy to become a productive, self-reliant and responsible member of society." & vbCrLf & vbCrLf &
                     "Specific Objectives:" & vbCrLf &
                     "1. Detect early signs and symptoms of illness/disabilities and deviations from normal;" & vbCrLf &
                     "2. Provide preventive and remedial measure, for simple and common ailments among the school population;" & vbCrLf &
                     "3. Coordinate with other health personnel, the translation of scientific knowledge to desirable health behavior;" & vbCrLf &
                     "4. Participate in the dissemination of health messages to teachers and pupils;" & vbCrLf &
                     "5. Create awareness among school children, personnel and administrators on the importance of health and safety. Monitor the implementation 
                     of the standards of school health nursing program relative to the school plant;" & vbCrLf &
                     "6. Establish/Strengthen linkages with government and non-government organization for school-community health work;" & vbCrLf &
                     "7. Encourage the provision of needed health facilities;" & vbCrLf &
                     "8. Utilize tried and tested medicinal plants for the treatment of common ailments;" & vbCrLf &
                     "9. Provide opportunities for research and studies on health related concerns." & vbCrLf & vbCrLf &
                     "Policies and Guidelines:" & vbCrLf &
                     "1. All newly appointed school nurses shall undergo orientation/ in-service training" & vbCrLf &
                     "2. The Nurse-in-charge shall undergo with the orientation or training with the guidelines from the Department of Education." & vbCrLf &
                     "3. Applicants must satisfactorily meet the requirements needed." & vbCrLf &
                     "4. Position of school nurses who are on leave without pay shall be filled up as soon as possible until incumbent reinstates." & vbCrLf &
                     "5. School nurses shall upgrade their professional preparation. They shall be encouraged to take Graduate Studies in public health/school
                     nursing education/public administration and management/health education and to attend seminars, workshops, conferences related to health and nursing." & vbCrLf &
                     "6. Regular in-service training for school nurses shall be provided. Scholarship grants shall be made available to deserving/qualified 
                     school nurses who have been in the service for two years or more." & vbCrLf &
                     "7. School nurses who have teaching load shall be required to take 18 units of education units." & vbCrLf &
                     "8. School nurses shall participate in health and nutrition activities by:" & vbCrLf &
                     "9. Training teachers as health guardians as well as helping other groups with related functions at different level." & vbCrLf &
                     "10. Giving lectures/health talks to different classes at different grade levels and other audiences about health/nutrition topics." & vbCrLf &
                     "11. Scientifically tried and tested medicinal plants shall be utilized for the treatment of common ailments. (Bayabas, Bawang, Lagundi, Sambong,
                     Acapulco, Herba-Buena, Ampalaya, Niyog-Niyogan, Tsaang-Gubat, Ampalaya)" & vbCrLf &
                     "12. Teachers/pupils/students/ shall be trained in the preparation and utilization of tried and tested 10 medicinal plants." & vbCrLf &
                     "13. All school shall maintain functional school clinics." & vbCrLf &
                     "14. School nurses shall establish/strengthen coordination with government and non-government agencies for
                     support/resource generation and involvement in school community health activities." & vbCrLf &
                     "15. A Nurse-In-Charge shall be designated from among the public health nurses in the division. The selection shall 
                     be based on management skills, work performance, leadership qualities, full knowledge on the health and nutrition 
                     programs and projects, dedication and commitment." & vbCrLf &
                     "16. Performance Appraisal Report and Civil Service Form 48 of school nurses shall be initialed by the Nurse-In-Charge and duly signed by the School Head." & vbCrLf &
                     "17. Data bank shall be established in every school clinic to include records of the current health and nutritional
                     status of the school children, situation on the health care delivery, school environment, health facilities, the status of
                     the health education activities, etc. that are properly filed for planning, research and other purposes." & vbCrLf &
                     "18. Medicines and medical supplies shall be made available." & vbCrLf &
                     "19. The Nurse-In-Charge should coordinate with the Medical Officer and School Head in the procurement of medicines and medical supplies." & vbCrLf & vbCrLf &
                     "School nurse shall have the following targets:" & vbCrLf &
                     "School visits ------------------------- 4-6 times/month." & vbCrLf &
                     "Health assessment----------------500 students/month or 90-98% of examination pupil/student population" & vbCrLf &
                     "Classroom health talk -------------- 4-6 lectures/nurse/month" & vbCrLf &
                     "Organization/reorganization------- one per school/nurse/ of school-community" & vbCrLf &
                     "Conduct of community ------------- one per nurse/month assemblies" & vbCrLf &
                     "1. Nurses in vocational/secondary school teaching 2 classes of health subjects shall render 6 hours of nursing service.
                     For school nurses teaching more than 2 classes of health subjects, they shall be paid honoraria." & vbCrLf &
                     "2. Health examinations of enrollees shall start during the National School Enrollment Day (NSED) up to September 30 of every year." & vbCrLf &
                     "3. School nurses shall be allowed to attend annual congress/conventions/seminars/workshops based on memorandum issued for the purpose." & vbCrLf &
                     "SCOPE OF WORK" & vbCrLf &
                    "The school nurses With their experience And knowledge Of the changing growth And behavioral patterns
                    Of children are In a unique position In the school setting assist the children In acquiring health knowledge,
                    in developing attitudes And practices conducive to healthful living. The duties And functions of the 
                    School nurse can be well stated through the fours components of the school health And nutrition program. " & vbCrLf &
                    "A.Health And Nutrition Education " & vbCrLf &
                    "1. Gives health lectures/talks to classes Or pupils before And after any health activity Or procedure And on 
                    different levels, on different health And nutrition topics. " & vbCrLf &
                    "2. Confers with the teachers about the kind of follow-up needed by the pupils. " & vbCrLf &
                    "3. Demonstrates to teacher the different screening procedures And their implication to the learning process. " & vbCrLf &
                    "4. Conduct the different screening procedures Like vision test, hearing test, height And weight measurement, health examination/assessment of pupils." & vbCrLf &
                    "5. Assist teachers in the selection of appropriate health And nutrition instructional materials." & vbCrLf &
                    "6. Acts as resource person in health classes And other health related activities. " & vbCrLf &
                    "7. Initiates/assists in planning in-service trainings And seminars for teachers on current health And nutrition problems. " & vbCrLf &
                    "8. Initiates/conducts training of teachers as school health guardians. " & vbCrLf &
                    "9. Assists the administrators in providing the school with adequate health education references for pupils And teachers. " & vbCrLf &
                    "B.Healthful School Living " & vbCrLf &
                    "1. Helps supervise the maintenance of safe, healthful And sanitary conditions of the school plant. " & vbCrLf &
                    "2. Looks into the sanitation of the lunch counter, in the selection, preparation And serving of food. " & vbCrLf &
                    "3. Encourages the promotion of wholesome interpersonal relationship. " & vbCrLf &
                    "4. Assists the administrator in the organization of a healthful school day. " & vbCrLf &
                    "5. Encourages the school administrator to provide safe And sanitary health facilities. " & vbCrLf &
                    "C.Health And Nutrition Services" & vbCrLf &
                    "1. Helps organize a functional school clinic. " & vbCrLf &
                    "2. Conducts individual health And nutrition assessment/examination. " & vbCrLf &
                    "3. Treats common ailment identified. " & vbCrLf &
                    "4. Provide health guidance And counseling to pupils found with defects. " & vbCrLf &
                    "5. Render first aid treatment. " & vbCrLf &
                    "6. Utilizes tried And tested medicinal plants. " & vbCrLf &
                    "7. Isolates cases of communicable diseases And refers them to the medical officer Or any health agencies for proper diagnosis And management. " & vbCrLf &
                    "8. Identifies, refers And follow through exceptional And physically handicapped children. " & vbCrLf &
                    "D.School-Community Coordination for Health And Nutrition " & vbCrLf &
                    "1. Follows-up cases of sick children, teachers And other school personnel through home/hospital visits. " & vbCrLf &
                    "2. Confers with parents/teachers concerning the health status of pupils/students. " & vbCrLf &
                    "3. Initiates/reactivates the organization of the school-community health council. " & vbCrLf &
                    "4. Coordinates with the community health agencies regarding proper management And referrals And other health And nutrition projects. " & vbCrLf &
                    "5. Coordinates with the community health agencies regarding proper management And referrals And other health And nutrition projects. " & vbCrLf &
                    "6. Acts as resource person in school-community health related activities. " & vbCrLf &
                    "7. Conducts school-community assemblies. " & vbCrLf &
                    "e.Other Related Health And Nutrition Activities " & vbCrLf &
                    "1. Participates in meetings/conferences And other health And nutrition related activities. " & vbCrLf &
                    "2. Initiates projects related to health And nutrition education/service. " & vbCrLf &
                    "3. Conducts school health And nutrition survey And utilizes results for planning research And other purposes. " & vbCrLf &
                    "4. Conducts action research in relation to school health And health education." & vbCrLf &
                    " 5. Participates in the evaluation of the school health And nutrition programs And projects. " & vbCrLf &
                    "6. Consolidates, prepares And submits required promptly And regularly. " & vbCrLf &
                    "7. Establish health And nutrition data bank. " & vbCrLf &
                    "DUTIES And RESPONSIBILITIES OF SCHOOL CLINIC NURSE." & vbCrLf &
                    "1.	Prevent illnesses And injuries among students, faculty And staff." & vbCrLf &
                    "2.	Promote psychological And physiological health through health education." & vbCrLf &
                    "3.	Initiates And conducts staff development activities to upgrade the competencies of the school nurses And first aid teachers. " & vbCrLf &
                    "4.	Monitors And evaluates the implementation of health And nutrition programs And projects. " & vbCrLf &
                    "5.	Prepares drafts of memoranda/communications to the field. " & vbCrLf &
                    "6.	Coordinates And collaborates with government And non-government agencies regarding the implementation of health programs And projects. " & vbCrLf &
                    "7.	Cooperates with other agencies in emergency And relief works during epidemics, disaster calamities And other health-related activities. " & vbCrLf &
                    "8.	Prepares And consolidates the school nurses on both psychological And physiological accomplishment reports." & vbCrLf &
                    "9.	Recommends medicines And other medical supplies for school health nursing services. " & vbCrLf &
                    "Plan of Work" & vbCrLf &
                    "For effective implementation of School Health Nursing Program, the school nurse should carefully plan her work." & vbCrLf &
                    " A.School And Classroom Visit " & vbCrLf &
                    "The schedule Of visits shall be prepared In advance, And in close coordination with other members of the school health team. " & vbCrLf &
                    "B.Activities" & vbCrLf &
                    "1. School Health And Nutrition Survey. This shall be done initially to provide date for evaluation And for planning purposes.
                    The survey shall include among others the current health And nutritional status of school children, situation on health facilities
                    as well as actual status of health education activities undertaken by the teachers And health personnel.
                    A survey form Is available for this purpose. Results of the survey should be discussed with other members of 
                    the health team in order that identified health needs maybe addressed. " & vbCrLf &
                    "2. Putting up of a functional school clinic. R.A. 124 mandates that all schools are to provide school 
                    clinics for the treatment of minor ailments And emergency cases. " & vbCrLf &
                    "3. Pupils/Students health And nutrition assessment/examination. To detect cases of ailments And deviations
                    from normal among the school children, nurses shall perform health And nutrition assessment/examination.
                    This activity Is aligned with the expanded role of the school nurses. " & vbCrLf &
                    "4. Referral of cases. Cases discovered during health And nutrition assessment/examination that need 
                    further management shall be referred to appropriate health personnel/agencies." & vbCrLf &
                    "When medical officers are Not available, cases may be referred to any of the following " & vbCrLf &
                    "a.Public health agencies " & vbCrLf &
                    "1. Municipal/provincial health officer " & vbCrLf &
                    "2. Provincial/community/district hospitals " & vbCrLf &
                    "3. Social welfare service " & vbCrLf &
                    "b.Private entities " & vbCrLf &
                    "1. Private Or family physicians " & vbCrLf &
                    "2. Civic organization" & vbCrLf &
                    "The school And community should recognize the need To provide treatment And other social services
                    For children whose parents are financially unable To secure such services. The teacher And school nurse who 
                    notice a pupil With any sign Of social, emotional maladjustment, mental Or physical diseases/ailments should refer him/her 
                    To medical officer, voluntary health Or welfare agencies. " & vbCrLf &
                    "5. School Plant Inspection. The school plant shall be inspected in order to provide a healthful environment 
                    And safety in schools. Aside from the minimum standard for schools in relation, to school site, area, location, space, 
                    school building, sanitation, classrooms And other rooms And facilities, schools shall be inspected for size, lighting, 
                    ventilation And arrangement of seats. Particular attention shall focus on the provision And maintenance of toilets, 
                    school clinics, water supplies, sanitation of school canteen And safety of foods being served. " & vbCrLf &
                    "6. Attendance to emergency cases. It Is incumbent upon the nurse to attend to emergency cases while he/she Is in school. 
                    However, in his/her absence, the school has the responsibility of attending to emergency cases at all times. 
                    The teacher as school health guardian shall assume such responsibility. " & vbCrLf &
                    "7. Organizing/reactivating/reorganizing School Community Health Council. The school nurse shall initiate/encourage 
                    the organization/reactivation of School-Community Health Council, the membership of which shall come from both school
                    And community. A set of officers shall be elected to manage the Council. Each set of officers shall be encouraged to
                    put up one school-community project during their term. Members of the community should be motivated to take active
                    participation in the solution of school-community health-related problems And concerns. The school nurse shall conduct
                    school-community assemblies to interpret the school health problems/programs to the community. " & vbCrLf &
                    "8. Establish data bank on school health activities." & vbCrLf &
                    "The following records And reports shall form part of the data bank" & vbCrLf &
                    "a.Daily treatment in the school clinic " & vbCrLf &
                    "b.Records of the school visits (RHU And school health personnel) " & vbCrLf &
                    "c.Inspection Report of the School Health Personnel " & vbCrLf &
                    "d.Health And Nutritional Status of School Children " & vbCrLf &
                    "e.Records of emergency cases attended to And referrals made f. Inventory of clinic equipment And supplies " & vbCrLf &
                    "g.Health education activities in school " & vbCrLf &
                    "h.School health service records of accomplishments " & vbCrLf &
                    "i.Records of officers/officials of the School-Community Health Council And their accomplishments. " & vbCrLf &
                    "9. Health Education Activities. Each school nurse shall plan a training program And conducts conferences, workshops And forums 
                    on health for the teachers as school health guardians And includes all students And parents. The school nurse shall serve as
                    resource person on any related activity. She shall prepare health communication messages/materials on the prevention And control 
                    of commonly found ailments among students which shall be communicated to the teachers during staff meetings. " & vbCrLf &
                    "10. Basic First Aid And Management Training. This Is an annual training for classrooms representatives as medics And training for
                    faculty And staff first aid response to emergency situation during class. The training includes discussions on the basic first aid 
                    management And return demonstrations on their learning from the discsussion. " & vbCrLf &
                    "Standard School Clinic " & vbCrLf &
                    "The School clinic should be located In a strategic area that Is accessible To the school children. It should be functional, well - 
                    lighted And properly ventilated. It should have the following facilities: an examination room; treatment room, dental treatment room, 
                    drinking, handwashing And toilet facilities. There should be a comfortable waiting area for the school children to rest as they wait
                    for their turns to be treated Or attended to. " & vbCrLf &
                    "The school clinic should contain the following basic equipment, supplies And materials, to wit " & vbCrLf &
                    "A.Equipment " & vbCrLf &
                    "1. Sphygmomanometer " & vbCrLf &
                    "2. Stethoscope " & vbCrLf &
                    "3. Weighing Scale " & vbCrLf &
                    "4. Sterilizer/boiler " & vbCrLf &
                    "5. Examination bed 36 X 75 X 30 " & vbCrLf &
                    "6. Medicine/treatment cabinet" & vbCrLf &
                    "7. Water jar/jug" & vbCrLf &
                    "8. Dressing cart" & vbCrLf &
                    "9. Clinic furniture" & vbCrLf &
                    "a. Office/writing table" & vbCrLf &
                    "b. Stock cabinet" & vbCrLf &
                    "c. Chairs" & vbCrLf &
                    "d. Footstool (half-moon shaped) 22 wide, 12 long, and 11 high" & vbCrLf &
                    "e. Stools for pupils/students, patient, and nurse/first aid teacher" & vbCrLf &
                    "10. Waste cans with covers for solid and liquid waste. Liquid wastes shall be placed under the footstool. 
                    During the treatment, the cover shall be removed." & vbCrLf &
                    "11. Clinic linens like bedsheets, bath towels, hand/face towels, pillowcases, mattresses." & vbCrLf &
                    "B. Machines and Uses" & vbCrLf &
                    "1. Ophthalmic Ointment - Eye infection" & vbCrLf &
                    "2. Eye Drops - Eye wash" & vbCrLf &
                    "3. Otic Drops - Ear infection" & vbCrLf &
                    "4. Cough syrup/tablets - Cough" & vbCrLf &
                    "5. Nasal Decongestants - Colds" & vbCrLf &
                    "6. Antispasmodics - Abdominal pain" & vbCrLf &
                    "7. Antacids - Hyperacidity" & vbCrLf &
                    "8. Antidiarrhea/Oral hydration tablet - Loose bowel movement" & vbCrLf &
                    "9. Analgesic/Antipyretic - Headache/fever" & vbCrLf &
                    "10. Aromatic Spirit of Ammonia - Fainting, dizziness" & vbCrLf &
                    "11. Tincture of Arnica - Hematoma, sprain" & vbCrLf &
                    "12. Anti-allergy tablets - Allergy" & vbCrLf &
                    "13. Caladryl Lotion/Ointment - Urticaria, Allergy" & vbCrLf &
                    "14. Ap-ap Solution/Salicylic Acid 10% - Tinea Flava" & vbCrLf &
                    "15. Whitfield Ointment - Ringworm" & vbCrLf &
                    "16. Topical Ointment - Infected wounds" & vbCrLf &
                    "17. Antiseptics - Disinfectant" & vbCrLf &
                    "18. Zinc Oxide Ointment - Scabies" & vbCrLf &
                    "19. Benzyl Benzoate Solution - Scabies, pediculosis" & vbCrLf &
                    "20. Ichthyol or Belladonna Ointment - Carbuncle, boil" & vbCrLf &
                    "21. Lysol 10%/Zephiran 1:10,000 - For disinfecting forceps, other instruments" & vbCrLf &
                    "C. Supplies and Other Equipment" & vbCrLf &
                    "1. Cotton, cotton balls, cotton pledgets" & vbCrLf &
                    "2. Gauze bandages" & vbCrLf &
                    "3. Plaster/adhesive tape" & vbCrLf &
                    "4. Band-aid strips" & vbCrLf &
                    "5. Soap dish with soap" & vbCrLf &
                    "6. Medicine glasses" & vbCrLf &
                    "7. Pair of scissors" & vbCrLf &
                    "8. Pair of forceps" & vbCrLf &
                    "9. Medicine droppers" & vbCrLf &
                    "10. Applicators, tongue depressors, splints" & vbCrLf &
                    "11. Basin, round" & vbCrLf &
                    "12. Kidney basin" & vbCrLf &
                    "13. Drinking glasses" & vbCrLf &
                    "14. Tray" & vbCrLf &
                    "15. Clinical thermometer" & vbCrLf &
                    "16. Ice cap" & vbCrLf &
                    "17. Hot water bag" & vbCrLf &
                    "18. Bottles/jars for cotton balls, cotton pledgets, tablets" & vbCrLf &
                    "19. Elastic bandage" & vbCrLf &
                    "The medicines / medical supplies in the treatment cabinet shall be arranged in the following manner" & vbCrLf &
                    "1. First upper shelf – from left to right – Eye And ear medicines, internal medicines " & vbCrLf &
                    "2. Second middle shelf – external medicines Like creams And ointment, antiseptics " & vbCrLf &
                    "3. Lower shelf " & vbCrLf &
                    "a.Jar for gauze dressing " & vbCrLf &
                    "b.Jar for cotton balls " & vbCrLf &
                    "c.Jar for cotton pledgets " & vbCrLf &
                    "d.Bottle of Antiseptics (for washing of wound Like Hydrogen Peroxide, Lysol 1%, others) " & vbCrLf &
                    "e.Adhesive tape / plaster " & vbCrLf &
                    "f.Pair of scissors " & vbCrLf &
                    "g.Kidney basin " & vbCrLf &
                    "h.A pair of forceps " & vbCrLf &
                    "i.Container for Lysol Solution 10% Or Zephiran solution for disinfecting the forceps in between treatments. " & vbCrLf &
                    "Important:" & vbCrLf &
                    "•	Remove And dry the pair of forceps at the end of the day. " & vbCrLf &
                    "•	The school medicinal garden should be located near the clinic, as much as possible. " & vbCrLf &
                    "•	It must have the ten recommended medicinal plants. " & vbCrLf &
                    "•	Potted medicinal plants may be provided inside the clinic for aesthetic And medicinal uses. " & vbCrLf &
                    "HEALTH APPRAISAL ACTIVITIES TO BE PERFORMED BY THE SCHOOL NURSE " & vbCrLf &
                    "I.Health Assessment – It Is the examination Of the eyes, ears, nose, throat, neck, mouth, skin, Extremities, posture,
                    nutritional status, heart And lungs.It differs from health inspection in that it Is more complete And extensive. " & vbCrLf &
                    "A.Frequency" & vbCrLf &
                    "1. Health assessment should be done once a year. Priority should be given to New enrollees And transferees on the National
                    School Enrollment Day (NSED) during the first month of the school year Or academic year. The first year students should likewise be given priority. " & vbCrLf &
                    "2. Pupils/students in other grades/year levels shall be examined once a year too. " & vbCrLf &
                    "B.Aims" & vbCrLf &
                    "1. To discover signs of illness, physical Or behavioral defects Or abnormality; " & vbCrLf &
                    "2. To check on the habits of pupils on cleanliness; " & vbCrLf &
                    "3. To treat common ailments needing treatment; " & vbCrLf &
                    "4. To help parents determine ways of correcting defects; " & vbCrLf &
                    "5. To find ways And means of preventing the progress of defects And ailments which cannot be corrected. " & vbCrLf &
                    "C.Materials Needed" & vbCrLf &
                    "1. A well-lighted room " & vbCrLf &
                    "2. Tray with towel lining containing tongue depressors, penlight, oral thermometer, alcohol, stethoscopes etc." & vbCrLf &
                    "3. Tables And chairs " & vbCrLf &
                    "4. School Health Examination Card " & vbCrLf &
                    "D.Procedure" & vbCrLf &
                    "1. Before the examination Is conducted, the nurse should explain to the pupils in simple terms, the aims of the procedure
                    And how this will benefit them. " & vbCrLf &
                    "2. Explain the different steps in the procedure-that the different parts of their body shall be inspected And examined for cleanliness
                    And abnormal conditions. " & vbCrLf &
                    "3. Pupils should be assessed one by one, observing their gait, posture, odor, general appearance And state of health. " & vbCrLf &
                    "4. Findings should be recorded during the examination. " & vbCrLf &
                    "5. After the examination, the nurse should tell the class her general findings Like-how clean And healthy they are And the pupils 
                    can see her in the clinic if necessary. " & vbCrLf &
                    "e.Follow-up; " & vbCrLf &
                    "1. The results of the health assessment should be discussed with the teacher so that she will understand her pupils better. " & vbCrLf &
                    "2. If necessary, parents should be called for a conference, for proper guidance And advice. " & vbCrLf &
                    "3. Home visits should be made for follow up cases, if necessary. " & vbCrLf &
                    "4. Referrals should be done for pupils who need to be referred. " & vbCrLf &
                    "II.Rapid Classroom Inspection – It Is a fast inspection Of the pupils In the classroom Or While the pupils are In their lines outside Of 
                    the classroom noting their general cleanliness, signs And symptoms of illness And treatment Or corrections made. " & vbCrLf &
                    "A.Frequency" & vbCrLf &
                    "1. It should be done after a long vacation, between health examination, Or when there Is an impending Or actual epidemic. " & vbCrLf &
                    "B.Aims" & vbCrLf &
                    "1. To detect early signs of symptoms of a disease especially communicable diseases. " & vbCrLf &
                    "2. To note corrections And have been made. " & vbCrLf &
                    "3. To note the general cleanliness of the pupils. " & vbCrLf &
                    "C.Needed Facility And Material " & vbCrLf &
                    "1. A well-lighted place Like the entrance of a room, corridor " & vbCrLf &
                    "2. HNC Revised Form 58 used during consolidation of health assessment. " & vbCrLf &
                    "D.Procedures" & vbCrLf &
                    "1. Instruct the children to file past the nurse, showing their hands Or fingers, Or ant part of the body to look into. " & vbCrLf &
                    "2. If rapid classroom inspection Is done during an epidemic, special attention should be given to signs And symptoms peculiar to the disease. " & vbCrLf &
                    "3. Record New findings. " & vbCrLf &
                    "e.Follow-up " & vbCrLf &
                    "1. Discuss the findings with the classroom teacher as soon as possible. " & vbCrLf &
                    "2. Any case found which requires more careful inspection should be examined in the clinic." & vbCrLf &
                    "III.Vision Testing – It concerns with the examination of the visual acuity of pupils. The appraisal of Visual Is 
                    accomplished through continuous observation by the teacher And screening examinations' of both eyes which are necessary 
                    for the continual and satisfactory appraisal of the school children vision. " & vbCrLf &
                    "A.Frequency" & vbCrLf &
                    "1. Test for visual acuity should be done once a year, preferably at the beginning of the school year. " & vbCrLf &
                    "B.Aim" & vbCrLf &
                    "1. To test the visual acuity of the school children. " & vbCrLf &
                    "C.Materials Needed" & vbCrLf &
                    "1. Snellen's Chart - E. Chart or symbol chart - Letter chart or literate chart or alphabet chart " & vbCrLf &
                    "2. Black cardboard / eye cover " & vbCrLf &
                    "3. Letter E symbol " & vbCrLf &
                    "4. Pointer Or a piece of stick " & vbCrLf &
                    "5. Ruler " & vbCrLf &
                    "D.Procedure Preparation for Testing " & vbCrLf &
                    "1. Post the chart at the eye level of the child in a place with sufficient space And light without glare. " & vbCrLf &
                    "2. Using a ruler, measure 20 feet from the chart, at the end of which a line shall be drawn where the pupils shall stand during the testing. " & vbCrLf &
                    "3. If the child has eyeglasses, test vision with eyeglasses first, then without glasses. " & vbCrLf &
                    "4. The children should be tested one by one. " & vbCrLf &
                    "Techniques of Testing " & vbCrLf &
                    "1. Test the right eye first. Instruct the child to cover the left eye with a cardboard, taking care Not to press the eyeball. " & vbCrLf &
                    "2. Tell the child that as you point to each letter, he must show you, using his three fingers Or letter E symbol the direction of the E. " & vbCrLf &
                    "3. Point to the letters at random for each line, starting from the top line down to the last line. Use a pointer, Not a pen Or pencil. " & vbCrLf &
                    "4. Note the last line in which the child can read without error And record the fraction printed at the end of this line.
                    This Is the visual acuity of the eye. " & vbCrLf &
                    "5. Repeat the same procedure with the left eye. " & vbCrLf &
                    "6. If the child cannot see the biggest letter on the chart, record this as less than 20/200. " & vbCrLf &
                    "7. There must be only one reading per eye. " & vbCrLf &
                    "Reminders:" & vbCrLf &
                    "1. Vision testing should only be done during the early part of the school year. " & vbCrLf &
                    "2. It may be done inside the classroom. " & vbCrLf &
                    "3. The symbol chart can be used for all grades. The letter chart may be used if it Is available in higher grades. " & vbCrLf &
                    "4. The chart should be removed when Not in used so that the children will Not memorize the letters. " & vbCrLf &
                    "5. Do Not allow the pointer to cast a shadow on the chart. " & vbCrLf &
                    "6. More than two (2) errors show inability to read that line. " & vbCrLf &
                    "7. Do Not obscure the letter with the pointer. " & vbCrLf &
                    "8. Findings should be recorded immediately. " & vbCrLf &
                    "9. The teachers should watch for the signs of: " & vbCrLf &
                    "a.Impaired vision - Holding head In a peculiar position - Watery eyes - Loss Of line reading - Confusion In reading - 
                    Complaints Of the child Like headache, dizziness, discomfort in reading And confusion in recognition of letters. " & vbCrLf &
                    "b.Disease -Redness – Swelling - Scaling - Loss of lashes – Discharges" & vbCrLf &
                    "e.Follow-up " & vbCrLf &
                    "1. Any child with a vision worse than 20/30 should be given immediate attention. " & vbCrLf &
                    "2. Refer to the child physician Or hospital for proper diagnosis And management. " & vbCrLf &
                    "3. Pupils with defective vision should be seated in front. " & vbCrLf &
                    "4. Parents should be informed of the defective vision of their children. " & vbCrLf &
                    "IV.Height And Weight Measurement – It Is a procedure Of evaluating the tallness Or the shortness Of a pupil. It Is the simplest,
                    easy to accomplish And acceptable parameters' in determining the nutritional status of any given population. " & vbCrLf &
                    "A.Frequency" & vbCrLf &
                    "1. Measurement of height And weight Is done at the beginning And end of the school year. " & vbCrLf &
                    "2. Pupils who are recipients of participant in any rehabilitative supplementary feeding program should be weighted every quarter. " & vbCrLf &
                    "B.Aim" & vbCrLf &
                    "1. To determine the nutritional status of the school children " & vbCrLf &
                    "C.Materials Needed" & vbCrLf &
                    "1. Weighing scale, preferable beam balance " & vbCrLf &
                    "2. Tape measure " & vbCrLf &
                    "3. Triangular board Or chalk board " & vbCrLf &
                    "4. Revised HNC Form 58 / School Health Examination Card " & vbCrLf &
                    "5. Thumb tacks " & vbCrLf &
                    "D.Preparations" & vbCrLf &
                    "1. Any footwear should be removed, pockets emptied And minimum clothing be worn. " & vbCrLf &
                    "2. Urinary bladder should be emptied prior to weight taking. " & vbCrLf &
                    "3. Weighing should Not be done after a full meal. " & vbCrLf &
                    "4. The height And weight of the child should be taken at the same time And day to provide a common basis for the computation of the child's age. " & vbCrLf &
                    "5. If tape measure Is being used to measure the height, it should be placed against a flay wall. " & vbCrLf &
                    "6. If the children to be measured vary in height, measure 20 centimeters from the floor before fastening the tape measure 
                    on the wall And add 20 centimeters to the actual reading. " & vbCrLf &
                    "7. Care must be taken to get an accurate weight. The beam must Not cling to the upper Or lower bar, but must swing freely.
                    Always place the sliding weight to the zero. " & vbCrLf &
                    "8. The weight must be read to the tenth of a kilo And the height in centimeter. " & vbCrLf &
                    "e.Procedures" & vbCrLf &
                    "Measurement in Height " & vbCrLf &
                    "1. Instruct the child to stand erect with heels together against the wall, that he straighten his spine so that his heels, buttocks,
                    back And head touches the tape measure. " & vbCrLf &
                    "2. Bring the triangular board Or chalk box down on the child's head not too tightly and being sure that it is flat against the wall. " & vbCrLf &
                    "3. Read the height to the nearest 0.5 centimeter. " & vbCrLf &
                    "4. Record the weight." & vbCrLf &
                    "F.How to compute the age of the school child. " & vbCrLf &
                    "1. Long Method Age of the child in years And months (as of last birthdate) " & vbCrLf &
                    "Compute the child's age to nearest month using the formula: " & vbCrLf &
                    "- Date when measurements were taken minus his birthdate. " & vbCrLf &
                    "Use corresponding numbers for the months, e.g. 1 for January, 2 for February, 3 for March, etc. - For example – Juan, 
                    a Grade 1 pupil, was born on January 3, 1971. His height and weight measurement were taken on June 21, 1977." & vbCrLf &
                    "Formula: Year Month Day Date when measurements were taken 77 6 21 Minus birthday 71 1 03 Juan's age is 6 years 06 5 18 and five months.
Disregard the extra numbers of days."

        End With

        Panel1.Controls.Add(txtContent)   ' Set the background color of the form to white
        Me.BackColor = Color.White

        ' Set up the TextBox properties
        With txtContent
            .Multiline = True
            .ScrollBars = ScrollBars.Vertical ' Enable vertical scrolling
            .ReadOnly = True ' Make the TextBox read-only
            .Dock = DockStyle.Fill ' Fill the panel
            .Padding = New Padding(10) ' Optional: Adjust padding
            .BackColor = Color.White ' Set TextBox background color to white
            .ForeColor = Color.Black ' Set TextBox text color to black for better readability
            .Text = "XAVIER ACADEMY" & vbCrLf &
                     "The School Health Nursing Program" & vbCrLf &
                     "(adapted and modified from 1997 DepEd School Health Manual)" & vbCrLf & vbCrLf &
                     "The holistic approach to strengthen health and nutrition is attained through the Redesigned Approach in School Health Nursing (RASHN)
                     officially adopted through DECS Memorandum No. 37, series 1991. This is restricted procedure in providing school health nursing services with 
                     a considerable length of time spent for the activities done in a package during the school visits of the nurse. The RASHN is based on the philosophy 
                     that the academic performance of the pupils and the instructional outcomes are determined by the quality of health of the school
                     population and the community where they come from." & vbCrLf & vbCrLf &
                     "General Objective:" & vbCrLf &
                     "Provide quality nursing service and education to develop the child physically, mentally, socially and 
                     spiritually healthy to become a productive, self-reliant and responsible member of society." & vbCrLf & vbCrLf &
                     "Specific Objectives:" & vbCrLf &
                     "1. Detect early signs and symptoms of illness/disabilities and deviations from normal;" & vbCrLf &
                     "2. Provide preventive and remedial measure, for simple and common ailments among the school population;" & vbCrLf &
                     "3. Coordinate with other health personnel, the translation of scientific knowledge to desirable health behavior;" & vbCrLf &
                     "4. Participate in the dissemination of health messages to teachers and pupils;" & vbCrLf &
                     "5. Create awareness among school children, personnel and administrators on the importance of health and safety. Monitor the implementation 
                     of the standards of school health nursing program relative to the school plant;" & vbCrLf &
                     "6. Establish/Strengthen linkages with government and non-government organization for school-community health work;" & vbCrLf &
                     "7. Encourage the provision of needed health facilities;" & vbCrLf &
                     "8. Utilize tried and tested medicinal plants for the treatment of common ailments;" & vbCrLf &
                     "9. Provide opportunities for research and studies on health related concerns." & vbCrLf & vbCrLf &
                     "Policies and Guidelines:" & vbCrLf &
                     "1. All newly appointed school nurses shall undergo orientation/ in-service training" & vbCrLf &
                     "2. The Nurse-in-charge shall undergo with the orientation or training with the guidelines from the Department of Education." & vbCrLf &
                     "3. Applicants must satisfactorily meet the requirements needed." & vbCrLf &
                     "4. Position of school nurses who are on leave without pay shall be filled up as soon as possible until incumbent reinstates." & vbCrLf &
                     "5. School nurses shall upgrade their professional preparation. They shall be encouraged to take Graduate Studies in public health/school
                     nursing education/public administration and management/health education and to attend seminars, workshops, conferences related to health and nursing." & vbCrLf &
                     "6. Regular in-service training for school nurses shall be provided. Scholarship grants shall be made available to deserving/qualified 
                     school nurses who have been in the service for two years or more." & vbCrLf &
                     "7. School nurses who have teaching load shall be required to take 18 units of education units." & vbCrLf &
                     "8. School nurses shall participate in health and nutrition activities by:" & vbCrLf &
                     "9. Training teachers as health guardians as well as helping other groups with related functions at different level." & vbCrLf &
                     "10. Giving lectures/health talks to different classes at different grade levels and other audiences about health/nutrition topics." & vbCrLf &
                     "11. Scientifically tried and tested medicinal plants shall be utilized for the treatment of common ailments. (Bayabas, Bawang, Lagundi, Sambong,
                     Acapulco, Herba-Buena, Ampalaya, Niyog-Niyogan, Tsaang-Gubat, Ampalaya)" & vbCrLf &
                     "12. Teachers/pupils/students/ shall be trained in the preparation and utilization of tried and tested 10 medicinal plants." & vbCrLf &
                     "13. All school shall maintain functional school clinics." & vbCrLf &
                     "14. School nurses shall establish/strengthen coordination with government and non-government agencies for
                     support/resource generation and involvement in school community health activities." & vbCrLf &
                     "15. A Nurse-In-Charge shall be designated from among the public health nurses in the division. The selection shall 
                     be based on management skills, work performance, leadership qualities, full knowledge on the health and nutrition 
                     programs and projects, dedication and commitment." & vbCrLf &
                     "16. Performance Appraisal Report and Civil Service Form 48 of school nurses shall be initialed by the Nurse-In-Charge and duly signed by the School Head." & vbCrLf &
                     "17. Data bank shall be established in every school clinic to include records of the current health and nutritional
                     status of the school children, situation on the health care delivery, school environment, health facilities, the status of
                     the health education activities, etc. that are properly filed for planning, research and other purposes." & vbCrLf &
                     "18. Medicines and medical supplies shall be made available." & vbCrLf &
                     "19. The Nurse-In-Charge should coordinate with the Medical Officer and School Head in the procurement of medicines and medical supplies." & vbCrLf & vbCrLf &
                     "School nurse shall have the following targets:" & vbCrLf &
                     "School visits ------------------------- 4-6 times/month." & vbCrLf &
                     "Health assessment----------------500 students/month or 90-98% of examination pupil/student population" & vbCrLf &
                     "Classroom health talk -------------- 4-6 lectures/nurse/month" & vbCrLf &
                     "Organization/reorganization------- one per school/nurse/ of school-community" & vbCrLf &
                     "Conduct of community ------------- one per nurse/month assemblies" & vbCrLf &
                     "1. Nurses in vocational/secondary school teaching 2 classes of health subjects shall render 6 hours of nursing service.
                     For school nurses teaching more than 2 classes of health subjects, they shall be paid honoraria." & vbCrLf &
                     "2. Health examinations of enrollees shall start during the National School Enrollment Day (NSED) up to September 30 of every year." & vbCrLf &
                     "3. School nurses shall be allowed to attend annual congress/conventions/seminars/workshops based on memorandum issued for the purpose." & vbCrLf &
                     "SCOPE OF WORK" & vbCrLf &
                    "The school nurses With their experience And knowledge Of the changing growth And behavioral patterns
                    Of children are In a unique position In the school setting assist the children In acquiring health knowledge,
                    in developing attitudes And practices conducive to healthful living. The duties And functions of the 
                    School nurse can be well stated through the fours components of the school health And nutrition program. " & vbCrLf &
                    "A.Health And Nutrition Education " & vbCrLf &
                    "1. Gives health lectures/talks to classes Or pupils before And after any health activity Or procedure And on 
                    different levels, on different health And nutrition topics. " & vbCrLf &
                    "2. Confers with the teachers about the kind of follow-up needed by the pupils. " & vbCrLf &
                    "3. Demonstrates to teacher the different screening procedures And their implication to the learning process. " & vbCrLf &
                    "4. Conduct the different screening procedures Like vision test, hearing test, height And weight measurement, health examination/assessment of pupils." & vbCrLf &
                    "5. Assist teachers in the selection of appropriate health And nutrition instructional materials." & vbCrLf &
                    "6. Acts as resource person in health classes And other health related activities. " & vbCrLf &
                    "7. Initiates/assists in planning in-service trainings And seminars for teachers on current health And nutrition problems. " & vbCrLf &
                    "8. Initiates/conducts training of teachers as school health guardians. " & vbCrLf &
                    "9. Assists the administrators in providing the school with adequate health education references for pupils And teachers. " & vbCrLf &
                    "B.Healthful School Living " & vbCrLf &
                    "1. Helps supervise the maintenance of safe, healthful And sanitary conditions of the school plant. " & vbCrLf &
                    "2. Looks into the sanitation of the lunch counter, in the selection, preparation And serving of food. " & vbCrLf &
                    "3. Encourages the promotion of wholesome interpersonal relationship. " & vbCrLf &
                    "4. Assists the administrator in the organization of a healthful school day. " & vbCrLf &
                    "5. Encourages the school administrator to provide safe And sanitary health facilities. " & vbCrLf &
                    "C.Health And Nutrition Services" & vbCrLf &
                    "1. Helps organize a functional school clinic. " & vbCrLf &
                    "2. Conducts individual health And nutrition assessment/examination. " & vbCrLf &
                    "3. Treats common ailment identified. " & vbCrLf &
                    "4. Provide health guidance And counseling to pupils found with defects. " & vbCrLf &
                    "5. Render first aid treatment. " & vbCrLf &
                    "6. Utilizes tried And tested medicinal plants. " & vbCrLf &
                    "7. Isolates cases of communicable diseases And refers them to the medical officer Or any health agencies for proper diagnosis And management. " & vbCrLf &
                    "8. Identifies, refers And follow through exceptional And physically handicapped children. " & vbCrLf &
                    "D.School-Community Coordination for Health And Nutrition " & vbCrLf &
                    "1. Follows-up cases of sick children, teachers And other school personnel through home/hospital visits. " & vbCrLf &
                    "2. Confers with parents/teachers concerning the health status of pupils/students. " & vbCrLf &
                    "3. Initiates/reactivates the organization of the school-community health council. " & vbCrLf &
                    "4. Coordinates with the community health agencies regarding proper management And referrals And other health And nutrition projects. " & vbCrLf &
                    "5. Coordinates with the community health agencies regarding proper management And referrals And other health And nutrition projects. " & vbCrLf &
                    "6. Acts as resource person in school-community health related activities. " & vbCrLf &
                    "7. Conducts school-community assemblies. " & vbCrLf &
                    "e.Other Related Health And Nutrition Activities " & vbCrLf &
                    "1. Participates in meetings/conferences And other health And nutrition related activities. " & vbCrLf &
                    "2. Initiates projects related to health And nutrition education/service. " & vbCrLf &
                    "3. Conducts school health And nutrition survey And utilizes results for planning research And other purposes. " & vbCrLf &
                    "4. Conducts action research in relation to school health And health education." & vbCrLf &
                    " 5. Participates in the evaluation of the school health And nutrition programs And projects. " & vbCrLf &
                    "6. Consolidates, prepares And submits required promptly And regularly. " & vbCrLf &
                    "7. Establish health And nutrition data bank. " & vbCrLf &
                    "DUTIES And RESPONSIBILITIES OF SCHOOL CLINIC NURSE." & vbCrLf &
                    "1.	Prevent illnesses And injuries among students, faculty And staff." & vbCrLf &
                    "2.	Promote psychological And physiological health through health education." & vbCrLf &
                    "3.	Initiates And conducts staff development activities to upgrade the competencies of the school nurses And first aid teachers. " & vbCrLf &
                    "4.	Monitors And evaluates the implementation of health And nutrition programs And projects. " & vbCrLf &
                    "5.	Prepares drafts of memoranda/communications to the field. " & vbCrLf &
                    "6.	Coordinates And collaborates with government And non-government agencies regarding the implementation of health programs And projects. " & vbCrLf &
                    "7.	Cooperates with other agencies in emergency And relief works during epidemics, disaster calamities And other health-related activities. " & vbCrLf &
                    "8.	Prepares And consolidates the school nurses on both psychological And physiological accomplishment reports." & vbCrLf &
                    "9.	Recommends medicines And other medical supplies for school health nursing services. " & vbCrLf &
                    "Plan of Work" & vbCrLf &
                    "For effective implementation of School Health Nursing Program, the school nurse should carefully plan her work." & vbCrLf &
                    " A.School And Classroom Visit " & vbCrLf &
                    "The schedule Of visits shall be prepared In advance, And in close coordination with other members of the school health team. " & vbCrLf &
                    "B.Activities" & vbCrLf &
                    "1. School Health And Nutrition Survey. This shall be done initially to provide date for evaluation And for planning purposes.
                    The survey shall include among others the current health And nutritional status of school children, situation on health facilities
                    as well as actual status of health education activities undertaken by the teachers And health personnel.
                    A survey form Is available for this purpose. Results of the survey should be discussed with other members of 
                    the health team in order that identified health needs maybe addressed. " & vbCrLf &
                    "2. Putting up of a functional school clinic. R.A. 124 mandates that all schools are to provide school 
                    clinics for the treatment of minor ailments And emergency cases. " & vbCrLf &
                    "3. Pupils/Students health And nutrition assessment/examination. To detect cases of ailments And deviations
                    from normal among the school children, nurses shall perform health And nutrition assessment/examination.
                    This activity Is aligned with the expanded role of the school nurses. " & vbCrLf &
                    "4. Referral of cases. Cases discovered during health And nutrition assessment/examination that need 
                    further management shall be referred to appropriate health personnel/agencies." & vbCrLf &
                    "When medical officers are Not available, cases may be referred to any of the following " & vbCrLf &
                    "a.Public health agencies " & vbCrLf &
                    "1. Municipal/provincial health officer " & vbCrLf &
                    "2. Provincial/community/district hospitals " & vbCrLf &
                    "3. Social welfare service " & vbCrLf &
                    "b.Private entities " & vbCrLf &
                    "1. Private Or family physicians " & vbCrLf &
                    "2. Civic organization" & vbCrLf &
                    "The school And community should recognize the need To provide treatment And other social services
                    For children whose parents are financially unable To secure such services. The teacher And school nurse who 
                    notice a pupil With any sign Of social, emotional maladjustment, mental Or physical diseases/ailments should refer him/her 
                    To medical officer, voluntary health Or welfare agencies. " & vbCrLf &
                    "5. School Plant Inspection. The school plant shall be inspected in order to provide a healthful environment 
                    And safety in schools. Aside from the minimum standard for schools in relation, to school site, area, location, space, 
                    school building, sanitation, classrooms And other rooms And facilities, schools shall be inspected for size, lighting, 
                    ventilation And arrangement of seats. Particular attention shall focus on the provision And maintenance of toilets, 
                    school clinics, water supplies, sanitation of school canteen And safety of foods being served. " & vbCrLf &
                    "6. Attendance to emergency cases. It Is incumbent upon the nurse to attend to emergency cases while he/she Is in school. 
                    However, in his/her absence, the school has the responsibility of attending to emergency cases at all times. 
                    The teacher as school health guardian shall assume such responsibility. " & vbCrLf &
                    "7. Organizing/reactivating/reorganizing School Community Health Council. The school nurse shall initiate/encourage 
                    the organization/reactivation of School-Community Health Council, the membership of which shall come from both school
                    And community. A set of officers shall be elected to manage the Council. Each set of officers shall be encouraged to
                    put up one school-community project during their term. Members of the community should be motivated to take active
                    participation in the solution of school-community health-related problems And concerns. The school nurse shall conduct
                    school-community assemblies to interpret the school health problems/programs to the community. " & vbCrLf &
                    "8. Establish data bank on school health activities." & vbCrLf &
                    "The following records And reports shall form part of the data bank" & vbCrLf &
                    "a.Daily treatment in the school clinic " & vbCrLf &
                    "b.Records of the school visits (RHU And school health personnel) " & vbCrLf &
                    "c.Inspection Report of the School Health Personnel " & vbCrLf &
                    "d.Health And Nutritional Status of School Children " & vbCrLf &
                    "e.Records of emergency cases attended to And referrals made f. Inventory of clinic equipment And supplies " & vbCrLf &
                    "g.Health education activities in school " & vbCrLf &
                    "h.School health service records of accomplishments " & vbCrLf &
                    "i.Records of officers/officials of the School-Community Health Council And their accomplishments. " & vbCrLf &
                    "9. Health Education Activities. Each school nurse shall plan a training program And conducts conferences, workshops And forums 
                    on health for the teachers as school health guardians And includes all students And parents. The school nurse shall serve as
                    resource person on any related activity. She shall prepare health communication messages/materials on the prevention And control 
                    of commonly found ailments among students which shall be communicated to the teachers during staff meetings. " & vbCrLf &
                    "10. Basic First Aid And Management Training. This Is an annual training for classrooms representatives as medics And training for
                    faculty And staff first aid response to emergency situation during class. The training includes discussions on the basic first aid 
                    management And return demonstrations on their learning from the discsussion. " & vbCrLf &
                    "Standard School Clinic " & vbCrLf &
                    "The School clinic should be located In a strategic area that Is accessible To the school children. It should be functional, well - 
                    lighted And properly ventilated. It should have the following facilities: an examination room; treatment room, dental treatment room, 
                    drinking, handwashing And toilet facilities. There should be a comfortable waiting area for the school children to rest as they wait
                    for their turns to be treated Or attended to. " & vbCrLf &
                    "The school clinic should contain the following basic equipment, supplies And materials, to wit " & vbCrLf &
                    "A.Equipment " & vbCrLf &
                    "1. Sphygmomanometer " & vbCrLf &
                    "2. Stethoscope " & vbCrLf &
                    "3. Weighing Scale " & vbCrLf &
                    "4. Sterilizer/boiler " & vbCrLf &
                    "5. Examination bed 36 X 75 X 30 " & vbCrLf &
                    "6. Medicine/treatment cabinet" & vbCrLf &
                    "7. Water jar/jug" & vbCrLf &
                    "8. Dressing cart" & vbCrLf &
                    "9. Clinic furniture" & vbCrLf &
                    "a. Office/writing table" & vbCrLf &
                    "b. Stock cabinet" & vbCrLf &
                    "c. Chairs" & vbCrLf &
                    "d. Footstool (half-moon shaped) 22 wide, 12 long, and 11 high" & vbCrLf &
                    "e. Stools for pupils/students, patient, and nurse/first aid teacher" & vbCrLf &
                    "10. Waste cans with covers for solid and liquid waste. Liquid wastes shall be placed under the footstool. 
                    During the treatment, the cover shall be removed." & vbCrLf &
                    "11. Clinic linens like bedsheets, bath towels, hand/face towels, pillowcases, mattresses." & vbCrLf &
                    "B. Machines and Uses" & vbCrLf &
                    "1. Ophthalmic Ointment - Eye infection" & vbCrLf &
                    "2. Eye Drops - Eye wash" & vbCrLf &
                    "3. Otic Drops - Ear infection" & vbCrLf &
                    "4. Cough syrup/tablets - Cough" & vbCrLf &
                    "5. Nasal Decongestants - Colds" & vbCrLf &
                    "6. Antispasmodics - Abdominal pain" & vbCrLf &
                    "7. Antacids - Hyperacidity" & vbCrLf &
                    "8. Antidiarrhea/Oral hydration tablet - Loose bowel movement" & vbCrLf &
                    "9. Analgesic/Antipyretic - Headache/fever" & vbCrLf &
                    "10. Aromatic Spirit of Ammonia - Fainting, dizziness" & vbCrLf &
                    "11. Tincture of Arnica - Hematoma, sprain" & vbCrLf &
                    "12. Anti-allergy tablets - Allergy" & vbCrLf &
                    "13. Caladryl Lotion/Ointment - Urticaria, Allergy" & vbCrLf &
                    "14. Ap-ap Solution/Salicylic Acid 10% - Tinea Flava" & vbCrLf &
                    "15. Whitfield Ointment - Ringworm" & vbCrLf &
                    "16. Topical Ointment - Infected wounds" & vbCrLf &
                    "17. Antiseptics - Disinfectant" & vbCrLf &
                    "18. Zinc Oxide Ointment - Scabies" & vbCrLf &
                    "19. Benzyl Benzoate Solution - Scabies, pediculosis" & vbCrLf &
                    "20. Ichthyol or Belladonna Ointment - Carbuncle, boil" & vbCrLf &
                    "21. Lysol 10%/Zephiran 1:10,000 - For disinfecting forceps, other instruments" & vbCrLf &
                    "C. Supplies and Other Equipment" & vbCrLf &
                    "1. Cotton, cotton balls, cotton pledgets" & vbCrLf &
                    "2. Gauze bandages" & vbCrLf &
                    "3. Plaster/adhesive tape" & vbCrLf &
                    "4. Band-aid strips" & vbCrLf &
                    "5. Soap dish with soap" & vbCrLf &
                    "6. Medicine glasses" & vbCrLf &
                    "7. Pair of scissors" & vbCrLf &
                    "8. Pair of forceps" & vbCrLf &
                    "9. Medicine droppers" & vbCrLf &
                    "10. Applicators, tongue depressors, splints" & vbCrLf &
                    "11. Basin, round" & vbCrLf &
                    "12. Kidney basin" & vbCrLf &
                    "13. Drinking glasses" & vbCrLf &
                    "14. Tray" & vbCrLf &
                    "15. Clinical thermometer" & vbCrLf &
                    "16. Ice cap" & vbCrLf &
                    "17. Hot water bag" & vbCrLf &
                    "18. Bottles/jars for cotton balls, cotton pledgets, tablets" & vbCrLf &
                    "19. Elastic bandage" & vbCrLf &
                    "The medicines / medical supplies in the treatment cabinet shall be arranged in the following manner" & vbCrLf &
                    "1. First upper shelf – from left to right – Eye And ear medicines, internal medicines " & vbCrLf &
                    "2. Second middle shelf – external medicines Like creams And ointment, antiseptics " & vbCrLf &
                    "3. Lower shelf " & vbCrLf &
                    "a.Jar for gauze dressing " & vbCrLf &
                    "b.Jar for cotton balls " & vbCrLf &
                    "c.Jar for cotton pledgets " & vbCrLf &
                    "d.Bottle of Antiseptics (for washing of wound Like Hydrogen Peroxide, Lysol 1%, others) " & vbCrLf &
                    "e.Adhesive tape / plaster " & vbCrLf &
                    "f.Pair of scissors " & vbCrLf &
                    "g.Kidney basin " & vbCrLf &
                    "h.A pair of forceps " & vbCrLf &
                    "i.Container for Lysol Solution 10% Or Zephiran solution for disinfecting the forceps in between treatments. " & vbCrLf &
                    "Important:" & vbCrLf &
                    "•	Remove And dry the pair of forceps at the end of the day. " & vbCrLf &
                    "•	The school medicinal garden should be located near the clinic, as much as possible. " & vbCrLf &
                    "•	It must have the ten recommended medicinal plants. " & vbCrLf &
                    "•	Potted medicinal plants may be provided inside the clinic for aesthetic And medicinal uses. " & vbCrLf &
                    "HEALTH APPRAISAL ACTIVITIES TO BE PERFORMED BY THE SCHOOL NURSE " & vbCrLf &
                    "I.Health Assessment – It Is the examination Of the eyes, ears, nose, throat, neck, mouth, skin, Extremities, posture,
                    nutritional status, heart And lungs.It differs from health inspection in that it Is more complete And extensive. " & vbCrLf &
                    "A.Frequency" & vbCrLf &
                    "1. Health assessment should be done once a year. Priority should be given to New enrollees And transferees on the National
                    School Enrollment Day (NSED) during the first month of the school year Or academic year. The first year students should likewise be given priority. " & vbCrLf &
                    "2. Pupils/students in other grades/year levels shall be examined once a year too. " & vbCrLf &
                    "B.Aims" & vbCrLf &
                    "1. To discover signs of illness, physical Or behavioral defects Or abnormality; " & vbCrLf &
                    "2. To check on the habits of pupils on cleanliness; " & vbCrLf &
                    "3. To treat common ailments needing treatment; " & vbCrLf &
                    "4. To help parents determine ways of correcting defects; " & vbCrLf &
                    "5. To find ways And means of preventing the progress of defects And ailments which cannot be corrected. " & vbCrLf &
                    "C.Materials Needed" & vbCrLf &
                    "1. A well-lighted room " & vbCrLf &
                    "2. Tray with towel lining containing tongue depressors, penlight, oral thermometer, alcohol, stethoscopes etc." & vbCrLf &
                    "3. Tables And chairs " & vbCrLf &
                    "4. School Health Examination Card " & vbCrLf &
                    "D.Procedure" & vbCrLf &
                    "1. Before the examination Is conducted, the nurse should explain to the pupils in simple terms, the aims of the procedure
                    And how this will benefit them. " & vbCrLf &
                    "2. Explain the different steps in the procedure-that the different parts of their body shall be inspected And examined for cleanliness
                    And abnormal conditions. " & vbCrLf &
                    "3. Pupils should be assessed one by one, observing their gait, posture, odor, general appearance And state of health. " & vbCrLf &
                    "4. Findings should be recorded during the examination. " & vbCrLf &
                    "5. After the examination, the nurse should tell the class her general findings Like-how clean And healthy they are And the pupils 
                    can see her in the clinic if necessary. " & vbCrLf &
                    "e.Follow-up; " & vbCrLf &
                    "1. The results of the health assessment should be discussed with the teacher so that she will understand her pupils better. " & vbCrLf &
                    "2. If necessary, parents should be called for a conference, for proper guidance And advice. " & vbCrLf &
                    "3. Home visits should be made for follow up cases, if necessary. " & vbCrLf &
                    "4. Referrals should be done for pupils who need to be referred. " & vbCrLf &
                    "II.Rapid Classroom Inspection – It Is a fast inspection Of the pupils In the classroom Or While the pupils are In their lines outside Of 
                    the classroom noting their general cleanliness, signs And symptoms of illness And treatment Or corrections made. " & vbCrLf &
                    "A.Frequency" & vbCrLf &
                    "1. It should be done after a long vacation, between health examination, Or when there Is an impending Or actual epidemic. " & vbCrLf &
                    "B.Aims" & vbCrLf &
                    "1. To detect early signs of symptoms of a disease especially communicable diseases. " & vbCrLf &
                    "2. To note corrections And have been made. " & vbCrLf &
                    "3. To note the general cleanliness of the pupils. " & vbCrLf &
                    "C.Needed Facility And Material " & vbCrLf &
                    "1. A well-lighted place Like the entrance of a room, corridor " & vbCrLf &
                    "2. HNC Revised Form 58 used during consolidation of health assessment. " & vbCrLf &
                    "D.Procedures" & vbCrLf &
                    "1. Instruct the children to file past the nurse, showing their hands Or fingers, Or ant part of the body to look into. " & vbCrLf &
                    "2. If rapid classroom inspection Is done during an epidemic, special attention should be given to signs And symptoms peculiar to the disease. " & vbCrLf &
                    "3. Record New findings. " & vbCrLf &
                    "e.Follow-up " & vbCrLf &
                    "1. Discuss the findings with the classroom teacher as soon as possible. " & vbCrLf &
                    "2. Any case found which requires more careful inspection should be examined in the clinic." & vbCrLf &
                    "III.Vision Testing – It concerns with the examination of the visual acuity of pupils. The appraisal of Visual Is 
                    accomplished through continuous observation by the teacher And screening examinations' of both eyes which are necessary 
                    for the continual and satisfactory appraisal of the school children vision. " & vbCrLf &
                    "A.Frequency" & vbCrLf &
                    "1. Test for visual acuity should be done once a year, preferably at the beginning of the school year. " & vbCrLf &
                    "B.Aim" & vbCrLf &
                    "1. To test the visual acuity of the school children. " & vbCrLf &
                    "C.Materials Needed" & vbCrLf &
                    "1. Snellen's Chart - E. Chart or symbol chart - Letter chart or literate chart or alphabet chart " & vbCrLf &
                    "2. Black cardboard / eye cover " & vbCrLf &
                    "3. Letter E symbol " & vbCrLf &
                    "4. Pointer Or a piece of stick " & vbCrLf &
                    "5. Ruler " & vbCrLf &
                    "D.Procedure Preparation for Testing " & vbCrLf &
                    "1. Post the chart at the eye level of the child in a place with sufficient space And light without glare. " & vbCrLf &
                    "2. Using a ruler, measure 20 feet from the chart, at the end of which a line shall be drawn where the pupils shall stand during the testing. " & vbCrLf &
                    "3. If the child has eyeglasses, test vision with eyeglasses first, then without glasses. " & vbCrLf &
                    "4. The children should be tested one by one. " & vbCrLf &
                    "Techniques of Testing " & vbCrLf &
                    "1. Test the right eye first. Instruct the child to cover the left eye with a cardboard, taking care Not to press the eyeball. " & vbCrLf &
                    "2. Tell the child that as you point to each letter, he must show you, using his three fingers Or letter E symbol the direction of the E. " & vbCrLf &
                    "3. Point to the letters at random for each line, starting from the top line down to the last line. Use a pointer, Not a pen Or pencil. " & vbCrLf &
                    "4. Note the last line in which the child can read without error And record the fraction printed at the end of this line.
                    This Is the visual acuity of the eye. " & vbCrLf &
                    "5. Repeat the same procedure with the left eye. " & vbCrLf &
                    "6. If the child cannot see the biggest letter on the chart, record this as less than 20/200. " & vbCrLf &
                    "7. There must be only one reading per eye. " & vbCrLf &
                    "Reminders:" & vbCrLf &
                    "1. Vision testing should only be done during the early part of the school year. " & vbCrLf &
                    "2. It may be done inside the classroom. " & vbCrLf &
                    "3. The symbol chart can be used for all grades. The letter chart may be used if it Is available in higher grades. " & vbCrLf &
                    "4. The chart should be removed when Not in used so that the children will Not memorize the letters. " & vbCrLf &
                    "5. Do Not allow the pointer to cast a shadow on the chart. " & vbCrLf &
                    "6. More than two (2) errors show inability to read that line. " & vbCrLf &
                    "7. Do Not obscure the letter with the pointer. " & vbCrLf &
                    "8. Findings should be recorded immediately. " & vbCrLf &
                    "9. The teachers should watch for the signs of: " & vbCrLf &
                    "a.Impaired vision - Holding head In a peculiar position - Watery eyes - Loss Of line reading - Confusion In reading - 
                    Complaints Of the child Like headache, dizziness, discomfort in reading And confusion in recognition of letters. " & vbCrLf &
                    "b.Disease -Redness – Swelling - Scaling - Loss of lashes – Discharges" & vbCrLf &
                    "e.Follow-up " & vbCrLf &
                    "1. Any child with a vision worse than 20/30 should be given immediate attention. " & vbCrLf &
                    "2. Refer to the child physician Or hospital for proper diagnosis And management. " & vbCrLf &
                    "3. Pupils with defective vision should be seated in front. " & vbCrLf &
                    "4. Parents should be informed of the defective vision of their children. " & vbCrLf &
                    "IV.Height And Weight Measurement – It Is a procedure Of evaluating the tallness Or the shortness Of a pupil. It Is the simplest,
                    easy to accomplish And acceptable parameters' in determining the nutritional status of any given population. " & vbCrLf &
                    "A.Frequency" & vbCrLf &
                    "1. Measurement of height And weight Is done at the beginning And end of the school year. " & vbCrLf &
                    "2. Pupils who are recipients of participant in any rehabilitative supplementary feeding program should be weighted every quarter. " & vbCrLf &
                    "B.Aim" & vbCrLf &
                    "1. To determine the nutritional status of the school children " & vbCrLf &
                    "C.Materials Needed" & vbCrLf &
                    "1. Weighing scale, preferable beam balance " & vbCrLf &
                    "2. Tape measure " & vbCrLf &
                    "3. Triangular board Or chalk board " & vbCrLf &
                    "4. Revised HNC Form 58 / School Health Examination Card " & vbCrLf &
                    "5. Thumb tacks " & vbCrLf &
                    "D.Preparations" & vbCrLf &
                    "1. Any footwear should be removed, pockets emptied And minimum clothing be worn. " & vbCrLf &
                    "2. Urinary bladder should be emptied prior to weight taking. " & vbCrLf &
                    "3. Weighing should Not be done after a full meal. " & vbCrLf &
                    "4. The height And weight of the child should be taken at the same time And day to provide a common basis for the computation of the child's age. " & vbCrLf &
                    "5. If tape measure Is being used to measure the height, it should be placed against a flay wall. " & vbCrLf &
                    "6. If the children to be measured vary in height, measure 20 centimeters from the floor before fastening the tape measure 
                    on the wall And add 20 centimeters to the actual reading. " & vbCrLf &
                    "7. Care must be taken to get an accurate weight. The beam must Not cling to the upper Or lower bar, but must swing freely.
                    Always place the sliding weight to the zero. " & vbCrLf &
                    "8. The weight must be read to the tenth of a kilo And the height in centimeter. " & vbCrLf &
                    "e.Procedures" & vbCrLf &
                    "Measurement in Height " & vbCrLf &
                    "1. Instruct the child to stand erect with heels together against the wall, that he straighten his spine so that his heels, buttocks,
                    back And head touches the tape measure. " & vbCrLf &
                    "2. Bring the triangular board Or chalk box down on the child's head not too tightly and being sure that it is flat against the wall. " & vbCrLf &
                    "3. Read the height to the nearest 0.5 centimeter. " & vbCrLf &
                    "4. Record the weight." & vbCrLf &
                    "F.How to compute the age of the school child. " & vbCrLf &
                    "1. Long Method Age of the child in years And months (as of last birthdate) " & vbCrLf &
                    "Compute the child's age to nearest month using the formula: " & vbCrLf &
                    "- Date when measurements were taken minus his birthdate. " & vbCrLf &
                    "Use corresponding numbers for the months, e.g. 1 for January, 2 for February, 3 for March, etc. - For example – Juan, 
                    a Grade 1 pupil, was born on January 3, 1971. His height and weight measurement were taken on June 21, 1977." & vbCrLf &
                    "Formula: Year Month Day Date when measurements were taken 77 6 21 Minus birthday 71 1 03 Juan's age is 6 years 06 5 18 and five months.
Disregard the extra numbers of days."

        End With

        Panel1.Controls.Add(txtContent)
    End Sub
End Class




