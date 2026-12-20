#!/usr/bin/env  python
# -*- coding: utf-8 -*-
"""
MLUtility.py

Created by Narayanan Chatapuram Krishnan on 2010-11-09.
Copyright (c) 2010 __CASAS__. All rights reserved.

This script contains some of the utility functions commonly used with machine learning/pattern recognition The functions defined in the script are
normalizedata:		Normalizes the data
scaledata:		Scales the data - makes mean = 0 and std = 1
computeperformance:	Computes the accuracy, error and confusion matrix
computeprobability:	Transforms the margins of classification into probability values using the logistic sigmoid function
PlotROC: Takes the tpr and fpr and plots the ROC curve with appropriate labels for each axis. The title of the figure can also be input as the third parameter

Modified by ckn on 12/30/2010
To take into account that the tstlabels need not contain the exact number of
classifiers, added an extra parameter to the computeperformance function that
takes in training labels. The cfmatrix is initialized with the number of unique
labels in the training data.

Modified by ckn on 12/31/2010
Changed the computeperformance function to take in variable number of arguments.
By default it takes only two arguments. The third argument is the number of labels
The function also computes precision and recall values for each of the classes.
"""
import math, scipy
import pylab as pl

def normalizedata(*args):
  data = args[0]
  if len(args) == 1:
    maxdata = data.max(0)
    mindata = data.min(0)
  else:
    maxdata = args[1]
    mindata = args[2]
  for i in range(data.shape[1]):
      if maxdata[i] != mindata[i]:
	data[:,i] = (data[:,i]-mindata[i])/(maxdata[i]-mindata[i])
  return data, maxdata, mindata

def scaledata(*args):
  data = args[0]
  if len(args) == 1:
    meandata = data.mean(axis=0)
    stddata = data.std(axis=0)
  else:
    meandata = args[1]
    stddata = args[2]
  for i in range(data.shape[1]):
      if stddata[i] != 0:
	data[:,i] = (data[:,i] - meandata[i])/stddata[i]
  return data, meandata, stddata

def computeperformance(*args):
    predict_label = args[0]
    tstlabel = args[1]
    accuracy = sum(predict_label == tstlabel)/float(len(tstlabel))
    error = 1-accuracy
    if len(args) > 2:
        labels = scipy.array(range(args[2]))+1
    else:
        labels = scipy.unique(tstlabel)
    # end if checking the number of labels
    cfmatrix = scipy.zeros((len(labels)+1,len(labels)+1))
    for i in range(len(labels)):
        for j in range(len(labels)):
            ind = [tstlabel == labels[i]]
            cfmatrix[i,j] = sum(predict_label[ind] == labels[j])
    # Calculate precision and recall values for each class
    for i in range(len(labels)):
        # recall
        if sum(cfmatrix[i,:]):
            cfmatrix[i,len(labels)] = cfmatrix[i,i]/sum(cfmatrix[i,:])
        else:
            cfmatrix[i,len(labels)] = 0
        # precision
        if sum(cfmatrix[:,i]):
            cfmatrix[len(labels),i] = cfmatrix[i,i]/sum(cfmatrix[:,i])
        else:
            cfmatrix[len(labels),i] = 0
    return accuracy, error, cfmatrix

def computeprobability(margin):
  phi = 2
  probas = scipy.zeros((margin.shape[0],1))
  for i in range(margin.shape[0]):
    probas[i] = 1/(1+math.exp(-margin[i]*phi))
  return probas

def plotROC(*args):
  fpr = args[0]
  tpr = args[1]
  if len(args) > 2:
     labelname = args[2]
  else:
     labelname = 'ROC Curve'
  pl.figure()
  pl.clf()
  pl.plot(fpr, tpr, label=labelname)
  pl.plot([0, 1], [0, 1], 'k--')
  pl.xlim([0.0,1.0])
  pl.ylim([0.0,1.0])
  pl.xlabel('False Positive Rate')
  pl.ylabel('True Positive Rate')
  pl.legend(loc="lower right")
  pl.show()
