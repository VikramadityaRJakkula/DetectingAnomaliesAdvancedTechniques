import csv
import scipy, math, MLUtility
from scikits.learn import svm
from numpy import *
from scikits.learn.metrics import roc, auc


"""

# Data file format
# No Annotation= 0
# Enter_Home = 1 
# Personal_Hygiene = 3
# Meal_Preparation = 4 
# Taking_Medication = 5
# Eating = 6
# Leave_Home = 7
# Sleeping_Not_in_Bed = 8 
# Bed_Toilet_Transition = 9
# Sleeping_in_Bed= 10
# Bathing = 11
# HouseKeeping = 12

Train.csv - This file has data where Anomaly is 0 
Test.csv - This file has data where Anomaly is 1 
Train-Final.csv - This file has data where Anomaly is 0 except items and labels
Test-Final.csv - This file has data where Anomaly is 1 except items and labels
Train-Label.csv - This file has all the labels where Anomaly is 0 
Test-Label.csv - This file has all the labels where Anomaly is 1


"""

# Data being stored
#traindata = ()
#tmptraindata = []
#testdata = ()
#tmptestdata = []
#mocsvm_model = []
#probas = []

train=array([],int)
test=array([],int)
train_label=array([],int)
test_label=array([],int)
test_anomaly=array([],int)
data_cols_total=11
label_cols_total=1;

i=0
print("Started Reading")

# Parse CSV Train file
train_parser = csv.reader(open('Train-Final.csv', 'rb'), delimiter=',', quotechar='|')

for row in train_parser:
 tmp_int=[int(x) for x in row]
 train=append(train,tmp_int)
 i=i+1
 
 
train.resize(i,data_cols_total)

i=0;

# Parse CSV Train-Label file
train_label_parser = csv.reader(open('Train-Label.csv', 'rb'), delimiter=',', quotechar='|')

for row in train_label_parser:
 tmp_int=[int(x) for x in row]
 train_label=append(train_label,tmp_int)
 i=i+1
 
#train_label.resize(i,label_cols_total)

i=0;

# Parse CSV Test file
test_parser = csv.reader(open('Test-Final.csv', 'rb'), delimiter=',', quotechar='|')

for row in test_parser:
 tmp_int=[int(x) for x in row]
 test=append(test,tmp_int)
 i=i+1
 
test.resize(i,data_cols_total)

i=0;

# Parse CSV Test-Label file
test_label_parser = csv.reader(open('Test-Label.csv', 'rb'), delimiter=',', quotechar='|')
 
for row in test_label_parser:
 tmp_int=[int(x) for x in row]
 test_label=append(test_label,tmp_int)
 i=i+1

 
#test_label.resize(i,label_cols_total)


# Parse CSV Test-Label file
test_anomaly_parser = csv.reader(open('Test-Anomaly.csv', 'rb'), delimiter=',', quotechar='|')
 
for row in test_anomaly_parser:
 tmp_int=[int(x) for x in row]
 test_anomaly=append(test_anomaly,tmp_int)
 i=i+1
 
 
#test_anomaly.resize(i,label_cols_total)

print("End Reading")
"""
#model = svm.OneClassSVM(nu=0.1,kernel='rbf',gamma=0)
#model.fit(tmp)

y_pred = model.predict(tmp)

print(model)
print(MLUtility.computeprobability(model.predict_margin(tmp)).transpose())
probas_=MLUtility.computeprobability(model.predict_margin(tmp)).transpose()

print("probas_ ndim=",probas_.ndim)
print("probas_ shape=",probas_.shape)

rows,cols=tmp.shape

half=int(rows/2)

label=array([1,2,3,4,5,6,7,8,9,10,1,2,3,4,5,6,7,8,9,10,1,2,3,4,5,6,7,8,9,10,1,2,3,4,5,6,7,8,9,10,1,2,3,4],int)

fpr, tpr, thresholds = roc(label[half:], probas_[:,1])
roc_auc = auc(fpr, tpr)
print "Area under the ROC curve : %f" % roc_auc
print("fpr=",fpr)
print("tpr=",tpr)
print("thresholds=",thresholds)

"""


#print("label shape=",label.shape)

#print(y_pred)


#probas[:,i] = MLUtility.computeprobability(mocsvm_model[i].predict_margin(tempdata)).transpose()
    # stretch the probability values to range in [0,1]
#    maxp = probas[:,i].max(0)
#    minp = probas[:,i].min(0)
#probas[:,i] = (probas[:,i]-minp)/(maxp-minp)
  
# Determining the output of the classifier
def testing(data,mocsvm_model,maxdata,mindata):
  print("data: ",data.shape)
  probas = scipy.zeros((data.shape[0],len(mocsvm_model)))
  for i in range(len(mocsvm_model)):
    #tempdata,tm,tn = MLUtility.normalizedata(data.copy(),maxdata[i,:],mindata[i,:])
    probas[:,i] = MLUtility.computeprobability(mocsvm_model[i].predict_margin(data)).transpose()
    #stretch the probability values to range in [0,1]
    maxp = probas[:,i].max(0)
    minp = probas[:,i].min(0)
    probas[:,i] = (probas[:,i]-minp)/(maxp-minp)
  return probas
  

 #Training function for learning the multiple one class SVM model
def training(data,label):
  mocsvm_model = []
  maxdata = 1
  #label=array([1,2,3,4,5,6,7,8,9,10],int)
  #label=train_label
  #scipy.zeros((len(scipy.unique(label)),data.shape[1]))
  mindata = 0 
  #scipy.zeros((len(scipy.unique(label)),data.shape[1]))
  cnt = 0
  onetoten = range(1,12)
  #for i in onetoten:
  for i in scipy.unique(label):
     #for every class learn a one class svm model
     #Learn an approximate value for gamma
    #print("i=",i," label=",label)
    tempdata =	data[(label==i),:]
    #tempdata, maxdata[cnt,:], mindata[cnt,:] = MLUtility.normalizedata(tempdata.copy())
    model = svm.OneClassSVM(nu=0.1,kernel='rbf',gamma=0,C=10)
    model.fit(tempdata)
     #append it to the list of models
    mocsvm_model.append(model)
    cnt = cnt + 1
  return mocsvm_model
  
def anomaly(anomaly_data,probas,threshold):
  probas_=probas
  rows,cols=probas_.shape
  anomaly_output=array([],int)
  # False Positive(Type1 Error)
  fp=0
  # False Negative(Type2 Error)
  fn=0
  
  
  #print("Probas_ SET =",probas_)
  print("probas_.shape=",probas_.shape)
  
  xcols=range(0,cols)
  xrows=range(0,rows)
  for x in xrows:
    flag=0
    for y in xcols:
     if(probas_[x,y]<threshold):
        #print("Probas_= ",probas_[x,y]," x = ",x," y = ",y," threshold = ",threshold )   	
        flag=flag+1
	
    #print("flag=",flag)
    print("anomaly_output=",anomaly_output)
	
    if(flag==(cols-1)):
     anomaly_output=append(anomaly_output,1)
    else:
     anomaly_output=append(anomaly_output,0)
  
  anomaly_cols=anomaly_data.size
  
  """
  print("anomaly_data.size=",anomaly_data.size)
  print("anomaly_data.shape",anomaly_data.shape)
  
  print("anomaly_output.size=",anomaly_output.size)
  print("anomaly_output.shape",anomaly_output.shape)
  """
  
  xcols=range(0,anomaly_cols)
  
  for x in xcols:
   #print(x,anomaly_data[x],anomaly_output[x])
   if((anomaly_data[x]==0)and(anomaly_output[x]==1)):
    fp=fp+1
	
   if((anomaly_data[x]==1)and(anomaly_output[x]==0)):
    fn=fn+1

  print("Type1 Error= ",fp/float(anomaly_cols))
  print("Type2 Error= ",fn/float(anomaly_cols))
	
  return fp/anomaly_cols,fn/anomaly_cols,anomaly_output
   

    
	 
	  
	  
	  
	  
	      
  



#  print(train(tmp))

#print(test(tmp,train(tmp),1,0))
probas_=testing(test,training(train,train_label),1,0)

#half=int(rows/2)


#print("probas_ ndim=",probas_.ndim)
#print("probas_ shape=",probas_.shape)

rows,cols=probas_.shape

#fpr, tpr, thresholds = roc(label[half:], probas_[:,1])
xcols=range(1,cols)


# Logging to text file
log = open("log.txt", 'w')
log.write("MOC SVM Models\n")

log.write(str(training(train,train_label)));

log.write("\nProbability\n")
log.write(str(probas_));

log.write("\n:: Metrics ::\n")

for x in xcols:
	fpr, tpr, thresholds = roc(test_label, probas_[:,x])
	roc_auc = auc(fpr, tpr)
	print "Area under the ROC curve : %f" % roc_auc

	print("fpr=",fpr)
	print("tpr=",tpr)
	print("thresholds=",thresholds)	
	#MLUtility.plotROC(fpr,tpr)
	
"""	
log.write("Area under the ROC curve :",roc_auc);
log.write("fpr=",fpr);
log.write("tpr=",tpr);
log.write("thresholds=",thresholds);
"""	
	
fp,fn,anomaly_out=anomaly(test_anomaly,probas_,0.5)
	

log.write("\nFinal Output\n")
log.write("\nType1 Error: ")
log.write(str(fp))
log.write("\nType2 Error: ")
log.write(str(fn))
log.write("\nAnomaly Output: ")
log.write(str(anomaly_out).replace('[',' ').replace(']', ' '))

	
log.close()
